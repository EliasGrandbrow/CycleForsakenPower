using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PowerSelection
    {
        private readonly Action<string> _logError;
        private readonly Action _onApplied;
        private readonly List<PendingPowerSelection> _pendingSelections = [];
        private Player _player;
        private long _worldUid;
        private string _selectedPowerId;
        private string _installedPowerId;

        internal PowerSelection(Action<string> logError, Action onApplied)
        {
            _logError = logError;
            _onApplied = onApplied;
        }

        internal bool IsPending => _pendingSelections.Count > 0;

        internal string GetSelectedPowerId(Player player)
        {
            return IsPending && player == _player ? _selectedPowerId : player.GetGuardianPowerName();
        }

        internal bool Begin(Player player, PowerDefinition power)
        {
            if (!CanSelect(player) || !PowerCatalog.IsUnlocked(player, power.Id))
            {
                return false;
            }

            if (GetSelectedPowerId(player) == power.Id)
            {
                return true;
            }

            var pendingPowerSelection = CreatePendingSelection(player, power);
            if (pendingPowerSelection == null)
            {
                return false;
            }

            if (!IsPending)
            {
                _player = player;
                _worldUid = ZNet.instance.GetWorldUID();
                _installedPowerId = player.GetGuardianPowerName();
            }
            _selectedPowerId = power.Id;
            _pendingSelections.Add(pendingPowerSelection);
            return true;
        }

        internal void Update()
        {
            if (!IsPending)
            {
                return;
            }
            if (!HasOriginalContext() || _player.GetGuardianPowerName() != _installedPowerId)
            {
                Cancel();
                return;
            }

            var completed = false;
            for (var index = 0; index < _pendingSelections.Count; )
            {
                var pendingPowerSelection = _pendingSelections[index];
                if (Time.time < pendingPowerSelection.ApplyAt)
                {
                    index++;
                    continue;
                }
                try
                {
                    if (PowerCatalog.IsUnlocked(_player, pendingPowerSelection.Power.Id))
                    {
                        _player.SetGuardianPower(pendingPowerSelection.Power.Id);
                        _installedPowerId = pendingPowerSelection.Power.Id;
                        Game.instance.IncrementPlayerStat(PlayerStatType.SetGuardianPower);
                    }
                }
                catch (Exception exception)
                {
                    Cancel();
                    _logError("Could not apply selected power: " + exception);
                    return;
                }
                // Completed effects retain their native lifetimes.
                _pendingSelections.RemoveAt(index);
                completed = true;
            }
            if (!IsPending)
            {
                _player = null;
                _selectedPowerId = null;
            }
            if (completed)
            {
                _onApplied();
            }
        }

        internal void Cancel()
        {
            foreach (var pendingPowerSelection in _pendingSelections)
            {
                DestroyEffects(pendingPowerSelection);
            }
            _pendingSelections.Clear();
            _player = null;
            _selectedPowerId = null;
            _onApplied();
        }

        private PendingPowerSelection CreatePendingSelection(Player player, PowerDefinition power)
        {
            var itemStand = power.ItemStand;
            if (!itemStand)
            {
                _logError("Could not find the game's trophy-stand effects for " + power.Id + ".");
                return null;
            }

            var pendingPowerSelection = new PendingPowerSelection
            {
                Power = power,
                ApplyAt = Time.time + Mathf.Max(itemStand.m_powerActivationDelay, 0.01f),
            };
            try
            {
                pendingPowerSelection.Effects.AddRange(
                    itemStand.m_activatePowerEffects.Create(player.transform.position, player.transform.rotation)
                );
                pendingPowerSelection.Effects.AddRange(
                    itemStand.m_activatePowerEffectsPlayer.Create(player.transform.position, Quaternion.identity, player.transform)
                );
            }
            catch (Exception exception)
            {
                DestroyEffects(pendingPowerSelection);
                _logError("Could not start power selection: " + exception);
                return null;
            }

            return pendingPowerSelection;
        }

        private static void DestroyEffects(PendingPowerSelection pendingPowerSelection)
        {
            foreach (var effect in pendingPowerSelection.Effects)
            {
                if (effect)
                {
                    UnityEngine.Object.Destroy(effect);
                }
            }
        }

        private bool HasOriginalContext()
        {
            return _player == Player.m_localPlayer && CanSelect(_player) && ZNet.instance.GetWorldUID() == _worldUid;
        }

        private static bool CanSelect(Player player)
        {
            return player && ZNet.instance && !player.IsDead() && !player.IsTeleporting() && !player.IsSleeping() && !player.InCutscene();
        }
    }
}
