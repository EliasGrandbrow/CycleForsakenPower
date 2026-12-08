using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class PowerIconProvider : IDisposable
    {
        private readonly ModConfig _modConfig;
        private readonly Dictionary<string, Sprite> _sprites = [];
        private readonly Action<string> _logError;

        internal PowerIconProvider(ModConfig modConfig, Action<string> logError)
        {
            _modConfig = modConfig;
            _logError = logError;
        }

        internal Sprite GetIcon(PowerDefinition powerDefinition)
        {
            if (UseOriginalSize)
            {
                return powerDefinition.TrophyIcon;
            }
            var name = "CycleForsakenPower.Icons." + _modConfig.IconPack.Value + "." + powerDefinition.Id + ".png";
            if (_sprites.TryGetValue(name, out var sprite))
            {
                return sprite ? sprite : powerDefinition.TrophyIcon;
            }
            Texture2D texture = null;
            try
            {
                using var stream = typeof(PowerIconProvider).Assembly.GetManifestResourceStream(name);
                if (stream == null)
                {
                    throw new InvalidOperationException("Missing embedded icon: " + name);
                }
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!ImageConversion.LoadImage(texture, memoryStream.ToArray(), true))
                {
                    throw new InvalidOperationException("Invalid PNG: " + name);
                }
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                _sprites.Add(name, sprite);
                return sprite;
            }
            catch (Exception exception)
            {
                if (texture)
                {
                    UnityEngine.Object.Destroy(texture);
                }
                _sprites[name] = null;
                _logError("Could not load trophy icon: " + exception);
                return powerDefinition.TrophyIcon;
            }
        }

        internal bool UseOriginalSize => _modConfig.IconPack.Value == IconPack.Original;

        public void Dispose()
        {
            foreach (var sprite in _sprites.Values)
            {
                if (!sprite)
                {
                    continue;
                }
                UnityEngine.Object.Destroy(sprite.texture);
                UnityEngine.Object.Destroy(sprite);
            }
            _sprites.Clear();
        }
    }
}
