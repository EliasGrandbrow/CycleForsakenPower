using System.Collections.Generic;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PendingPowerSelection
    {
        internal PowerDefinition Power { get; set; }
        internal float ApplyAt { get; set; }
        internal List<GameObject> Effects { get; } = [];
    }
}
