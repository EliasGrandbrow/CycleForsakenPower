using System;
using HarmonyLib;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PowerInput
    {
        private static Func<Player, bool> TakeInput { get; } =
            AccessTools.MethodDelegate<Func<Player, bool>>(AccessTools.Method(typeof(Player), "TakeInput"));
        private readonly ModConfig _modConfig;
        private readonly Controller _controller;
        private readonly PowerSelection _powerSelection;
        private Player _player;
        private PowerInputSource _source;
        private InputLayout _inputLayout;
        private long _worldUid;
        private float _pressedAt;
        private bool _consumed;
        private bool _activationBlocked;
        private bool _wheelCloseArmed;

        internal PowerInput(ModConfig modConfig, Controller controller, PowerSelection powerSelection)
        {
            _modConfig = modConfig;
            _controller = controller;
            _powerSelection = powerSelection;
        }

        internal bool HandlePowerInput(Player player)
        {
            if (player != Player.m_localPlayer)
            {
                return player.StartGuardianPower();
            }

            if (_player || _controller.IsOpen)
            {
                return false;
            }

            if (!_modConfig.UsesPowerHold)
            {
                return !_powerSelection.IsPending && player.StartGuardianPower();
            }

            Begin(player);
            return false;
        }

        internal void Begin(Player player)
        {
            if (_player || player != Player.m_localPlayer || !ZNet.instance)
            {
                return;
            }

            _player = player;
            _source =
                ZInput.GetButtonDown("GP") ? PowerInputSource.Keyboard
                : ZInput.IsNonClassicFunctionality() ? PowerInputSource.GamepadSticks
                : PowerInputSource.GamepadButton;
            _inputLayout = ZInput.InputLayout;
            _worldUid = ZNet.instance.GetWorldUID();
            _pressedAt = Time.unscaledTime;
            _activationBlocked = _powerSelection.IsPending;
            _consumed = false;
        }

        internal void Update(Player player)
        {
            if (TryCloseWheel(player))
            {
                return;
            }

            if (!_player || player != _player)
            {
                return;
            }

            _activationBlocked |= _powerSelection.IsPending;
            var held = IsHeld();
            var released = IsFullyReleased();
            if (ShouldCancel(player))
            {
                _consumed = true;
            }

            if (!_consumed)
            {
                // Give an elapsed hold priority even if release is observed in the same frame.
                if (Time.unscaledTime - _pressedAt >= _modConfig.PowerHoldSeconds.Value)
                {
                    _consumed = true;
                    _controller.Toggle();
                }
                else if (!held)
                {
                    _consumed = true;
                    if (!_activationBlocked)
                    {
                        player.StartGuardianPower();
                    }
                }
            }

            // Both stick buttons must be released before another combination can start.
            if (released)
            {
                Reset();
            }
        }

        internal void Reset()
        {
            _player = null;
            _consumed = false;
        }

        internal void ResetIfContextChanged()
        {
            if (!_player || _player != Player.m_localPlayer || !ZNet.instance || ZNet.instance.GetWorldUID() != _worldUid)
            {
                Reset();
            }
        }

        private bool TryCloseWheel(Player player)
        {
            if (!_controller.IsOpen)
            {
                _wheelCloseArmed = false;
                return false;
            }

            if (!_wheelCloseArmed)
            {
                _wheelCloseArmed = IsPowerInputReleased();
                return false;
            }

            if (!ZInput.GetButtonDown("GP") && !IsGamepadPowerPressed())
            {
                return false;
            }

            Reset();
            Begin(player);
            _consumed = true;
            _wheelCloseArmed = false;
            _controller.Toggle();
            return true;
        }

        private static bool IsGamepadPowerPressed()
        {
            return ZInput.IsGamepadActive()
                && !ZInput.GetButton("JoyAltKeys")
                && (
                    ZInput.InputLayout switch
                    {
                        InputLayout.Default => ZInput.GetButtonDown("JoyGP"),
                        InputLayout.Alternative1 or InputLayout.Alternative2 => ZInput.GetButton("JoyLStick")
                            && ZInput.GetButton("JoyRStick"),
                        InputLayout.Count => false,
                        _ => false,
                    }
                );
        }

        private static bool IsPowerInputReleased()
        {
            return !ZInput.GetButton("GP")
                && (
                    ZInput.InputLayout switch
                    {
                        InputLayout.Default => !ZInput.GetButton("JoyGP"),
                        InputLayout.Alternative1 or InputLayout.Alternative2 => !ZInput.GetButton("JoyLStick")
                            && !ZInput.GetButton("JoyRStick"),
                        InputLayout.Count => true,
                        _ => true,
                    }
                );
        }

        private bool ShouldCancel(Player player)
        {
            return player != Player.m_localPlayer
                || !ZNet.instance
                || ZNet.instance.GetWorldUID() != _worldUid
                || !TakeInput(player)
                || player.IsSleeping()
                || InputContext.IsInputBlocked()
                || Hud.InRadial()
                || Hud.IsPieceSelectionVisible()
                || (_source != PowerInputSource.Keyboard && ZInput.InputLayout != _inputLayout);
        }

        private bool IsHeld()
        {
            return _source switch
            {
                PowerInputSource.Keyboard => ZInput.GetButton("GP"),
                PowerInputSource.GamepadButton => ZInput.GetButton("JoyGP"),
                PowerInputSource.GamepadSticks => ZInput.GetButton("JoyLStick") && ZInput.GetButton("JoyRStick"),
                _ => false,
            };
        }

        private bool IsFullyReleased()
        {
            return _source == PowerInputSource.GamepadSticks ? !ZInput.GetButton("JoyLStick") && !ZInput.GetButton("JoyRStick") : !IsHeld();
        }
    }
}
