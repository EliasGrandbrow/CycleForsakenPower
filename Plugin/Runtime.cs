using System;
using BepInEx.Logging;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class Runtime : IDisposable
    {
        private readonly InputHandler _inputHandler;
        private readonly IconProvider _iconProvider;

        internal Runtime(MonoBehaviour monoBehaviour, ModConfig modConfig, ManualLogSource manualLogSource)
        {
            _iconProvider = new IconProvider(modConfig, message => manualLogSource.LogError(message));
            Controller = new Controller(monoBehaviour, _iconProvider, InputHandler.IsInputBlocked, message =>
                manualLogSource.LogError(message)
            );
            _inputHandler = new InputHandler(modConfig, Controller);
        }

        internal Controller Controller { get; }

        internal void Update()
        {
            Controller.Update();
            _inputHandler.Update();
        }

        public void Dispose()
        {
            Controller.Dispose();
            _iconProvider.Dispose();
        }
    }
}
