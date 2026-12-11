using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PowerSelection : IDisposable
    {
        private readonly Action<string> _logError;
        private readonly List<PendingPowerSelection> _pendingSelections = [];
        private readonly List<GameObject> _effects = [];
        private Player _player;
        private string _selectedPowerId;

        internal PowerSelection(Action<string> logError)
        {
            _logError = logError;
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
            }
            _selectedPowerId = power.Id;
            _pendingSelections.Add(pendingPowerSelection);
            return true;
        }

        internal void Update()
        {
            _effects.RemoveAll(effect => !effect);
            if (!IsPending && (!_player || _effects.Count == 0))
            {
                _player = null;
                return;
            }

            if (!_player || _player.IsDead())
            {
                Dispose();
                return;
            }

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
                    }
                }
                catch (Exception exception)
                {
                    _logError("Could not apply selected power: " + exception);
                }
                // Effects retain their native lifetimes even when applying the power fails.
                _pendingSelections.RemoveAt(index);
            }
            if (!IsPending)
            {
                _selectedPowerId = null;
            }
        }

        public void Dispose()
        {
            DestroyEffects(_effects);
            _effects.Clear();
            _pendingSelections.Clear();
            _player = null;
            _selectedPowerId = null;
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
            var effects = new List<GameObject>();
            try
            {
                effects.AddRange(itemStand.m_activatePowerEffects.Create(player.transform.position, player.transform.rotation));
                effects.AddRange(
                    itemStand.m_activatePowerEffectsPlayer.Create(player.transform.position, Quaternion.identity, player.transform)
                );
            }
            catch (Exception exception)
            {
                DestroyEffects(effects);
                _logError("Could not start power selection: " + exception);
                return null;
            }

            _effects.AddRange(effects);
            return pendingPowerSelection;
        }

        private static void DestroyEffects(IEnumerable<GameObject> effects)
        {
            foreach (var effect in effects)
            {
                if (!effect)
                {
                    continue;
                }
                if (ZNetScene.instance)
                {
                    ZNetScene.instance.Destroy(effect);
                }
                else
                {
                    UnityEngine.Object.Destroy(effect);
                }
            }
        }

        private static bool CanSelect(Player player)
        {
            return player && ZNet.instance && !player.IsDead() && !player.IsTeleporting() && !player.IsSleeping() && !player.InCutscene();
        }
    }
}
