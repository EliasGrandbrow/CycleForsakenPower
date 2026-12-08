using UnityEngine;
using Valheim.UI;

namespace CycleForsakenPower
{
    internal sealed class PowerRadialConfig : IRadialConfig
    {
        private readonly PowerWheelController _powerWheelController;

        internal PowerRadialConfig(PowerWheelController powerWheelController)
        {
            _powerWheelController = powerWheelController;
        }

        public string LocalizedName => string.Empty;

        public Sprite Sprite => null;

        public void InitRadialConfig(RadialBase radial)
        {
            _powerWheelController.Construct(radial);
        }
    }
}
