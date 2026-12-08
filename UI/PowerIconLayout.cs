using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CycleForsakenPower
{
    internal sealed class PowerIconLayout : IDisposable
    {
        private readonly Dictionary<RectTransform, Vector2> _originalSizes = [];

        internal void Apply(Image image, bool useOriginalSize)
        {
            image.preserveAspect = true;
            var rectTransform = image.rectTransform;
            if (!_originalSizes.ContainsKey(rectTransform))
            {
                _originalSizes.Add(rectTransform, rectTransform.sizeDelta);
            }
            rectTransform.sizeDelta = _originalSizes[rectTransform];
            if (!useOriginalSize || !image.sprite)
            {
                return;
            }
            var size = image.sprite.rect.size;
            var available = rectTransform.rect.size;
            var scale = Mathf.Min(1f, Mathf.Min(available.x / size.x, available.y / size.y));
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x * scale);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y * scale);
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
