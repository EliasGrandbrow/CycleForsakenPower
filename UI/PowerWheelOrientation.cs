using System;
using System.Collections.Generic;
using UnityEngine;
using Valheim.UI;

namespace CycleForsakenPower
{
    internal sealed class PowerWheelOrientation : IDisposable
    {
        private readonly Transform _wheelTransform;
        private readonly Quaternion _originalWheelRotation;
        private readonly Vector3 _originalWheelScale;
        private readonly Transform _centerIconTransform;
        private readonly Quaternion _originalCenterRotation;
        private readonly Dictionary<Transform, Quaternion> _iconRotations = [];

        internal PowerWheelOrientation(RadialBase radial, float scale)
        {
            _wheelTransform = radial.transform;
            _originalWheelRotation = _wheelTransform.localRotation;
            _originalWheelScale = _wheelTransform.localScale;
            Scale = float.IsNaN(scale) || float.IsInfinity(scale) ? 1f : Mathf.Clamp(scale, 0.25f, 1.5f);
            _wheelTransform.localScale = _originalWheelScale * Scale;
            _centerIconTransform = PowerWheelAccess.CenterIcon(PowerWheelAccess.ElementInfo(radial)).transform;
            _originalCenterRotation = _centerIconTransform.localRotation;
            TrackIcon(_centerIconTransform);
            _wheelTransform.localRotation = _originalWheelRotation * Quaternion.Euler(0f, 0f, -StartAngleDegrees);
        }

        private static float StartAngleDegrees => 180f - (3f * (360f / PowerCatalog.Powers.Count));

        internal float Scale { get; }

        internal static Vector2 ToNativeDirection(Vector2 direction)
        {
            return Quaternion.Euler(0f, 0f, StartAngleDegrees) * direction;
        }

        internal void TrackIcon(Transform iconTransform)
        {
            _iconRotations.Add(iconTransform, iconTransform.rotation);
        }

        internal void KeepIconsUpright()
        {
            foreach (var icon in _iconRotations)
            {
                if (icon.Key)
                {
                    icon.Key.rotation = icon.Value;
                }
            }
        }

        public void Dispose()
        {
            if (_wheelTransform)
            {
                _wheelTransform.localRotation = _originalWheelRotation;
                _wheelTransform.localScale = _originalWheelScale;
            }

            if (_centerIconTransform)
            {
                _centerIconTransform.localRotation = _originalCenterRotation;
            }

            _iconRotations.Clear();
        }
    }
}
