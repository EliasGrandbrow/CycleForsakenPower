using System;
using BepInEx.Logging;
using UnityEngine;

namespace ForsakenPowerWheel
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
            PowerInput = new PowerInput(modConfig, Controller);
        }

        internal Controller Controller { get; }

        internal PowerInput PowerInput { get; }

        internal void Update()
        {
            PowerInput.ResetIfContextChanged();
            Controller.Update();
            _inputHandler.Update();
        }

        public void Dispose()
        {
            PowerInput.Reset();
            Controller.Dispose();
            _iconProvider.Dispose();
        }
    }
}
