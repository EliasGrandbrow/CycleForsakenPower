using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PowerSelection
    {
        private readonly MonoBehaviour _monoBehaviour;
        private readonly Action<string> _logError;
        private readonly Action _onApplied;
        private readonly List<GameObject> _effects = [];
        private Coroutine _coroutine;
        private Player _player;
        private long _worldUid;
        private string _pendingPowerId;

        internal PowerSelection(MonoBehaviour monoBehaviour, Action<string> logError, Action onApplied)
        {
            _monoBehaviour = monoBehaviour;
            _logError = logError;
            _onApplied = onApplied;
        }

        private bool IsPending => _coroutine != null;

        internal bool Begin(Player player, PowerDefinition power)
        {
            if (!CanSelect(player) || !PowerCatalog.IsUnlocked(player, power.Id))
            {
                return false;
            }

            Update();
            if (IsPending && _pendingPowerId == power.Id)
            {
                return true;
            }

            if (player.GetGuardianPowerName() == power.Id)
            {
                Cancel(preserveEffects: true);
                return true;
            }

            var itemStand = power.ItemStand;
            if (!itemStand)
            {
                _logError("Could not find the game's trophy-stand effects for " + power.Id + ".");
                return false;
            }

            Cancel(preserveEffects: true);
            _player = player;
            _pendingPowerId = power.Id;
            _worldUid = ZNet.instance.GetWorldUID();
            var previousPower = player.GetGuardianPowerName();
            try
            {
                _effects.AddRange(itemStand.m_activatePowerEffects.Create(player.transform.position, player.transform.rotation));
                _effects.AddRange(
                    itemStand.m_activatePowerEffectsPlayer.Create(player.transform.position, Quaternion.identity, player.transform)
                );
                _coroutine = _monoBehaviour.StartCoroutine(ApplyAfterDelay(power, previousPower, itemStand.m_powerActivationDelay));
                return true;
            }
            catch (Exception exception)
            {
                Cancel();
                _logError("Could not start power selection: " + exception);
                return false;
            }
        }

        internal void Update()
        {
            if (IsPending && !HasOriginalContext())
            {
                Cancel();
            }
        }

        internal void Cancel(bool preserveEffects = false)
        {
            if (_coroutine != null)
            {
                _monoBehaviour.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            if (!preserveEffects)
            {
                foreach (var effect in _effects)
                {
                    if (effect)
                    {
                        UnityEngine.Object.Destroy(effect);
                    }
                }
            }

            _effects.Clear();
            _player = null;
            _pendingPowerId = null;
        }

        private IEnumerator ApplyAfterDelay(PowerDefinition power, string previousPower, float delaySeconds)
        {
            yield return new WaitForSeconds(Mathf.Max(delaySeconds, 0.01f));
            try
            {
                if (HasOriginalContext() && _player.GetGuardianPowerName() == previousPower && PowerCatalog.IsUnlocked(_player, power.Id))
                {
                    _player.SetGuardianPower(power.Id);
                    Game.instance.IncrementPlayerStat(PlayerStatType.SetGuardianPower);
                    _onApplied();
                }
            }
            catch (Exception exception)
            {
                _logError("Could not apply selected power: " + exception);
            }
            finally
            {
                // The game's effects own their normal lifetimes after a completed selection.
                _effects.Clear();
                _player = null;
                _coroutine = null;
                _pendingPowerId = null;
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
