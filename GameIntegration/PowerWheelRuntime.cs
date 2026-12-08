using System;
using BepInEx.Logging;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class PowerWheelRuntime : IDisposable
    {
        private readonly PowerWheelInput _powerWheelInput;

        internal PowerWheelRuntime(MonoBehaviour monoBehaviour, ModConfig modConfig, ManualLogSource manualLogSource)
        {
            PowerWheelController = new PowerWheelController(monoBehaviour, PowerWheelInput.IsInputBlocked, message =>
                manualLogSource.LogError(message)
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
        }
    }
}
