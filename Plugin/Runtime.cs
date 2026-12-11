using System;
using BepInEx.Logging;

namespace ForsakenPowerWheel
{
    internal sealed class Runtime : IDisposable
    {
        private readonly WheelInput _wheelInput;
        private readonly IconProvider _iconProvider;
        private readonly PowerSelection _powerSelection;

        internal Runtime(ModConfig modConfig, ManualLogSource manualLogSource)
        {
            _iconProvider = new IconProvider(modConfig, message => manualLogSource.LogError(message));
            _powerSelection = new PowerSelection(message => manualLogSource.LogError(message), () => Controller.RefreshUnlockedPowers());
            Controller = new Controller(_powerSelection, _iconProvider, message => manualLogSource.LogError(message));
            _wheelInput = new WheelInput(modConfig, Controller);
            PowerInput = new PowerInput(modConfig, Controller, _powerSelection);
        }

        internal Controller Controller { get; }

        internal PowerInput PowerInput { get; }

        internal void Update()
        {
            PowerInput.ResetIfContextChanged();
            _powerSelection.Update();
            Controller.Update();
            _wheelInput.Update();
        }

        public void Dispose()
        {
            PowerInput.Reset();
            try
            {
                _powerSelection.Cancel();
            }
            finally
            {
                try
                {
                    Controller.Dispose();
                }
                finally
                {
                    _iconProvider.Dispose();
                }
            }
        }
    }
}
