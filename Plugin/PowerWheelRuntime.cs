using System;
using BepInEx.Logging;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class PowerWheelRuntime : IDisposable
    {
        private readonly PowerWheelInput _powerWheelInput;
        private readonly PowerIconProvider _powerIconProvider;

        internal PowerWheelRuntime(MonoBehaviour monoBehaviour, ModConfig modConfig, ManualLogSource manualLogSource)
        {
            _powerIconProvider = new PowerIconProvider(modConfig, message => manualLogSource.LogError(message));
            PowerWheelController = new PowerWheelController(
                monoBehaviour,
                modConfig,
                _powerIconProvider,
                PowerWheelInput.IsInputBlocked,
                message => manualLogSource.LogError(message)
            );
            _powerWheelInput = new PowerWheelInput(modConfig, PowerWheelController);
        }

        internal PowerWheelController PowerWheelController { get; }

        internal void Update()
        {
            PowerWheelController.Update();
            _powerWheelInput.Update();
        }

        public void Dispose()
        {
            PowerWheelController.Dispose();
            _powerIconProvider.Dispose();
        }
    }
}
