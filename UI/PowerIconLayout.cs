using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CycleForsakenPower
{
    internal sealed class PowerIconLayout : IDisposable
    {
        private readonly Dictionary<RectTransform, Vector2> _originalSizes = [];

        internal void Apply(Image image, bool useOriginalSize, float wheelScale, float iconScale = 1f)
        {
            image.preserveAspect = true;
            var rectTransform = image.rectTransform;
            if (!_originalSizes.ContainsKey(rectTransform))
            {
                _originalSizes.Add(rectTransform, rectTransform.sizeDelta);
            }
            rectTransform.sizeDelta = _originalSizes[rectTransform];
            var size = rectTransform.rect.size;
            if (useOriginalSize && image.sprite)
            {
                var nativeSize = image.sprite.rect.size;
                var fit = Mathf.Min(1f, Mathf.Min(size.x / nativeSize.x, size.y / nativeSize.y));
                size = nativeSize * fit;
            }
            // Counteract root scaling for artwork only; sector geometry and center hit area still follow the wheel.
            var sizeMultiplier =
                (float.IsNaN(iconScale) || float.IsInfinity(iconScale) ? 1f : Mathf.Clamp(iconScale, 0.5f, 3f)) / wheelScale;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x * sizeMultiplier);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y * sizeMultiplier);
        }

        public void Dispose()
        {
            foreach (var originalSize in _originalSizes)
            {
                if (originalSize.Key)
                {
                    originalSize.Key.sizeDelta = originalSize.Value;
                }
            }
            _originalSizes.Clear();
        }
    }
}
