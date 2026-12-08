using UnityEngine;
using Valheim.UI;

namespace CycleForsakenPower
{
    internal sealed class RadialConfig : IRadialConfig
    {
        private readonly Controller _controller;

        internal RadialConfig(Controller controller)
        {
            _controller = controller;
        }

        public string LocalizedName => string.Empty;

        public Sprite Sprite => null;

        public void InitRadialConfig(RadialBase radial)
        {
            _controller.Construct(radial);
        }
    }
}
