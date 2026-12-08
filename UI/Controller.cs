using System;
using System.Collections.Generic;
using UnityEngine;
using Valheim.UI;

namespace ForsakenPowerWheel
{
    internal sealed class Controller
    {
        private readonly PowerSelection _powerSelection;
        private readonly IconProvider _iconProvider;
        private readonly RadialConfig _radialConfig;
        private readonly Func<bool> _isInputBlocked;
        private readonly Action<string> _logError;
        private readonly Dictionary<RadialMenuElement, PowerDefinition> _powersByElement = [];
        private readonly Dictionary<PowerDefinition, EmoteElement> _elementsByPower = [];
        private readonly Dictionary<GameObject, bool> _hiddenHints = [];
        private RadialBase _radialBase;
        private Player _player;
        private long _worldUid;
        private int _openFrame;
        private bool _closing;
        private Func<bool> _getConfirm;
        private Orientation _orientation;
        private IconLayout _iconLayout;

        internal Controller(MonoBehaviour monoBehaviour, IconProvider iconProvider, Func<bool> isInputBlocked, Action<string> logError)
        {
            _iconProvider = iconProvider;
            _powerSelection = new PowerSelection(monoBehaviour, logError);
            _radialConfig = new RadialConfig(this);
            _isInputBlocked = isInputBlocked;
            _logError = logError;
        }

        internal bool IsOpening { get; private set; }

        internal bool IsOpeningFor(RadialBase radial)
        {
            return IsOpening && radial == _radialBase;
        }

        internal bool Owns(RadialBase radial)
        {
            return radial && radial == _radialBase && radial.CurrentConfig == _radialConfig;
        }

        internal bool IsDisplaying(RadialBase radial)
        {
            return radial && radial == _radialBase && radial.Active && (Owns(radial) || (_closing && radial.CurrentConfig == null));
        }

        internal void Update()
        {
            _powerSelection.Update();
            if (!IsDisplaying(_radialBase))
            {
                RestoreHints();
                RestoreOrientation();
            }
            if (Owns(_radialBase) && !HasOriginalContext())
            {
                Close();
            }
        }

        internal void Toggle()
        {
            if (Owns(_radialBase))
            {
                Close();
                return;
            }

            var player = Player.m_localPlayer;
            if (
                _powerSelection.IsPending
                || !player
                || player.IsDead()
                || player.IsTeleporting()
                || player.IsSleeping()
                || player.InCutscene()
                || !Hud.instance
                || !Hud.instance.m_radialMenu
                || Hud.InRadial()
                || _isInputBlocked()
            )
            {
                return;
            }

            if (!RadialAccess.EnsureRadialData(Hud.instance))
            {
                _logError("Power wheel cannot open: native radial settings are unavailable.");
                return;
            }

            _radialBase = Hud.instance.m_radialMenu;
            _player = player;
            _worldUid = ZNet.instance.GetWorldUID();
            _openFrame = Time.frameCount;
            _closing = false;
            IsOpening = true;
            try
            {
                // Enter through the game's root config so input, state, and death cleanup are initialized normally.
                // Awake deactivates the native wheel on its first activation; finish that before Open sets its state.
                _radialBase.gameObject.SetActive(true);
                _radialBase.CanOpen = true;
                _radialBase.Open(Hud.instance.m_config);
                if (Owns(_radialBase))
                {
                    ZInput.SetMousePosition(_radialBase.InfoPosition);
                    RadialAccess.Deselect.Invoke(_radialBase, null);
                    UpdateCenter(_radialBase);
                    _orientation.KeepIconsUpright();
                }
            }
            catch (Exception exception)
            {
                Dispose();
                _logError("Could not open the power wheel: " + exception);
            }
            finally
            {
                IsOpening = false;
            }
        }

        internal bool InitializeFromNativeOpen(RadialBase radial)
        {
            if (!IsOpening || radial != _radialBase)
            {
                return false;
            }

            radial.OnInteractionDelay = PlayerController.SetTakeInputDelay;
            radial.ShouldAnimateIn = true;
            radial.Open(_radialConfig);
            return true;
        }

        internal void Construct(RadialBase radial)
        {
            RestoreOrientation();
            _orientation = new Orientation(radial, _iconProvider.UseOriginalSize ? 0.6f : 1f);
            _iconLayout = new IconLayout();
            _powersByElement.Clear();
            _elementsByPower.Clear();
            var elements = new List<RadialMenuElement>();
            foreach (var power in PowerCatalog.Powers)
            {
                var emoteElement = UnityEngine.Object.Instantiate(RadialData.SO.EmoteElement);
                _orientation.TrackIcon(emoteElement.Icon.transform);
                _elementsByPower.Add(power, emoteElement);
                UpdateElement(emoteElement, power);
                elements.Add(emoteElement);
            }

            // Keep native movement and click handling, but disable automatic hover/release/flick selection.
            radial.SetXYControls();
            var nativeMouseDirection = radial.GetMouseDirection;
            var nativeControllerDirection = radial.GetControllerDirection;
            radial.GetMouseDirection = () => Orientation.ToNativeDirection(nativeMouseDirection());
            radial.GetControllerDirection = () => Orientation.ToNativeDirection(nativeControllerDirection());
            radial.SetItemInteractionControls();
            var nativeClose = radial.GetClose;
            _getConfirm = radial.GetConfirm;
            radial.GetClose = () =>
            {
                if (Time.frameCount <= _openFrame || (!nativeClose() && !_isInputBlocked()))
                {
                    return false;
                }

                _closing = true;
                return true;
            };
            // Confirm after the native hover update, including when the pointer just left an empty sector or the center.
            // Keeping native OnInteract disabled also preserves its LastUsed element.
            radial.GetConfirm = () => false;
            radial.GetBack = () => false;
            radial.GetThrow = () => false;
            radial.GetOpenThrowMenu = () => false;
            radial.GetReleaseToUse = () => false;
            radial.GetFlick = () => false;
            radial.GetDoubleTap = () => false;
            radial.ConstructRadial(elements);
            for (var index = 0; index < elements.Count; index++)
            {
                // Native reparenting preserves world rotation; discard it under our rotated wheel root.
                elements[index].transform.localRotation = Quaternion.identity;
                var angleRadians = index * (2f * Mathf.PI / elements.Count);
                elements[index].LocalPosition =
                    new Vector2(Mathf.Sin(angleRadians), Mathf.Cos(angleRadians)) * RadialData.SO.ElementsDistance;
                elements[index].SetSegment(index, elements.Count);
            }
        }

        internal void RefreshUnlockedPowers()
        {
            if (!Owns(_radialBase) || _closing || !HasOriginalContext())
            {
                return;
            }
            foreach (var element in _elementsByPower)
            {
                UpdateElement(element.Value, element.Key);
            }
            UpdateCenter(_radialBase);
            _orientation.KeepIconsUpright();
        }

        private void UpdateElement(EmoteElement emoteElement, PowerDefinition powerDefinition)
        {
            var unlocked = PowerCatalog.IsUnlocked(_player, powerDefinition.Id) && powerDefinition.StatusEffect;
            emoteElement.Init(
                new EmoteDataMapping { Emote = Emotes.Count, Sprite = unlocked ? _iconProvider.GetIcon(powerDefinition) : null }
            );
            if (unlocked)
            {
                _iconLayout.Apply(emoteElement.Icon, _iconProvider.UseOriginalSize, _orientation.Scale);
                _powersByElement[emoteElement] = powerDefinition;
            }
            else
            {
                _powersByElement.Remove(emoteElement);
            }
            emoteElement.Activated = unlocked && _player.GetGuardianPowerName() == powerDefinition.Id ? 1f : 0f;
        }

        internal void AfterRadialUpdate(RadialBase radial)
        {
            if (!Owns(radial) || _closing)
            {
                return;
            }

            if (IsPointerInCenter(radial))
            {
                RadialAccess.Deselect.Invoke(radial, null);
            }
            else
            {
                RadialAccess.UpdateSelection.Invoke(radial, null);
                if (radial.Selected && !_powersByElement.ContainsKey(radial.Selected))
                {
                    RadialAccess.Deselect.Invoke(radial, null);
                }
            }

            UpdateCenter(radial);
            _orientation.KeepIconsUpright();
            if (Time.frameCount > _openFrame && _getConfirm())
            {
                Confirm(radial);
            }
        }

        internal void Dispose()
        {
            try
            {
                _powerSelection.Cancel();
            }
            finally
            {
                try
                {
                    if (_radialBase && (IsDisplaying(_radialBase) || IsOpening))
                    {
                        RadialAccess.Close.Invoke(_radialBase, [true]);
                    }
                }
                finally
                {
                    _powersByElement.Clear();
                    _elementsByPower.Clear();
                    try
                    {
                        RestoreHints();
                    }
                    finally
                    {
                        try
                        {
                            RestoreOrientation();
                        }
                        finally
                        {
                            _radialBase = null;
                            _player = null;
                        }
                    }
                }
            }
        }

        private void Confirm(RadialBase radial)
        {
            if (_closing || !HasOriginalContext())
            {
                return;
            }

            if (IsPointerInCenter(radial))
            {
                Close();
                return;
            }

            PowerDefinition power = null;
            if (ZInput.IsExclusiveGamepadActive())
            {
                if (radial.Selected)
                {
                    _powersByElement.TryGetValue(radial.Selected, out power);
                }
            }
            else
            {
                // Native interaction runs before its hover update. Resolve the click's actual angle, not the previous frame's sector.
                var direction = radial.GetMouseDirection();
                var index = UIMath.AngleToRadialPoint(UIMath.DirectionToAngleDegrees(direction), 360f / PowerCatalog.Powers.Count);
                power = PowerCatalog.Powers[index % PowerCatalog.Powers.Count];
            }

            if (power != null && _powerSelection.Begin(_player, power))
            {
                PlayerController.SetTakeInputDelay(RadialData.SO.InteractionDelay);
                Close();
            }
        }

        private void Close()
        {
            _closing = true;
            _radialBase.QueuedClose();
        }

        private bool HasOriginalContext()
        {
            return _player
                && _player == Player.m_localPlayer
                && !_player.IsDead()
                && ZNet.instance
                && ZNet.instance.GetWorldUID() == _worldUid;
        }

        private static bool IsPointerInCenter(RadialBase radial)
        {
            if (ZInput.IsExclusiveGamepadActive())
            {
                return false;
            }

            var rectTransform = RadialAccess.ElementInfo(radial).InfoTransform;
            var radiusPixels = rectTransform.TransformVector(Vector3.right * rectTransform.rect.width * 0.5f).magnitude;
            return ((Vector2)ZInput.pointerPosition - radial.InfoPosition).sqrMagnitude <= radiusPixels * radiusPixels;
        }

        internal void HideHints(KeyHintsRadial keyHintsRadial)
        {
            var hints = new[]
            {
                keyHintsRadial.m_gamepadInteract?.gameObject,
                keyHintsRadial.m_gamepadBack?.gameObject,
                keyHintsRadial.m_gamepadDrop?.gameObject,
                keyHintsRadial.m_gamepadDropMulti?.gameObject,
                keyHintsRadial.m_gamepadClose?.gameObject,
                keyHintsRadial.m_gamepadCloseTopLevel?.gameObject,
                keyHintsRadial.m_kbInteract,
                keyHintsRadial.m_kbBack,
                keyHintsRadial.m_kbDrop,
                keyHintsRadial.m_kbDropMulti,
                keyHintsRadial.m_kbClose,
                keyHintsRadial.m_kbCloseTopLevel,
            };
            foreach (var hint in hints)
            {
                if (!hint)
                {
                    continue;
                }

                if (!_hiddenHints.ContainsKey(hint))
                {
                    _hiddenHints.Add(hint, hint.activeSelf);
                }

                hint.SetActive(false);
            }
        }

        private void RestoreHints()
        {
            foreach (var hint in _hiddenHints)
            {
                if (hint.Key)
                {
                    hint.Key.SetActive(hint.Value);
                }
            }

            _hiddenHints.Clear();
        }

        private void RestoreOrientation()
        {
            _iconLayout?.Dispose();
            _iconLayout = null;
            _orientation?.Dispose();
            _orientation = null;
        }

        private void UpdateCenter(RadialBase radial)
        {
            var power =
                radial.Selected && _powersByElement.TryGetValue(radial.Selected, out var hoveredPower)
                    ? hoveredPower
                    : PowerCatalog.GetPower(_player.GetGuardianPowerName());
            var image = RadialAccess.CenterIcon(RadialAccess.ElementInfo(radial));
            image.sprite = power == null ? null : _iconProvider.GetIcon(power);
            _iconLayout.Apply(image, _iconProvider.UseOriginalSize, _orientation.Scale, 1.5f);
            image.gameObject.SetActive(image.sprite);
        }
    }
}
