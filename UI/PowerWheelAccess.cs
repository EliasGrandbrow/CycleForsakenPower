using System.Reflection;
using HarmonyLib;
using UnityEngine.UI;
using Valheim.UI;

namespace CycleForsakenPower
{
    internal static class PowerWheelAccess
    {
        internal static readonly AccessTools.FieldRef<RadialBase, int> MaxElements = AccessTools.FieldRefAccess<RadialBase, int>(
            "<MaxElementsPerLayer>k__BackingField"
        );

        internal static readonly AccessTools.FieldRef<RadialBase, float> SegmentSize = AccessTools.FieldRefAccess<RadialBase, float>(
            "m_segmentSize"
        );
        internal static readonly AccessTools.FieldRef<RadialBase, float> CursorThreshold = AccessTools.FieldRefAccess<RadialBase, float>(
            "m_cursorThreshold"
        );
        internal static readonly AccessTools.FieldRef<RadialBase, float> LayerFadeThreshold = AccessTools.FieldRefAccess<RadialBase, float>(
            "m_layerFadeThreshold"
        );
        internal static readonly AccessTools.FieldRef<RadialBase, int> LayerShowCount = AccessTools.FieldRefAccess<RadialBase, int>(
            "m_layerShowCount"
        );
        internal static readonly AccessTools.FieldRef<RadialBase, int> LayerFadeCount = AccessTools.FieldRefAccess<RadialBase, int>(
            "m_layerFadeCount"
        );
        internal static readonly AccessTools.FieldRef<RadialBase, ElementInfo> ElementInfo = AccessTools.FieldRefAccess<
            RadialBase,
            ElementInfo
        >("m_elementInfo");
        internal static readonly AccessTools.FieldRef<ElementInfo, Image> CenterIcon = AccessTools.FieldRefAccess<ElementInfo, Image>(
            "m_icon"
        );

        internal static readonly MethodInfo UpdateSegmentInfo = AccessTools.Method(typeof(RadialBase), "UpdateSegmentInfo");
        internal static readonly MethodInfo UpdateSelection = AccessTools.Method(typeof(RadialBase), "UpdateSelection");
        internal static readonly MethodInfo Deselect = AccessTools.Method(typeof(RadialBase), "Deselect");
        internal static readonly MethodInfo Close = AccessTools.Method(typeof(RadialBase), "Close");

        internal static bool EnsureRadialData(Hud hud)
        {
            if (RadialData.SO)
            {
                return true;
            }
            var radialDataInitializer = hud.GetComponentInChildren<RadialDataInitializer>(true);
            if (!radialDataInitializer)
            {
                return false;
            }
            var radialDataSO =
                AccessTools.Field(typeof(RadialDataInitializer), "_dataObject").GetValue(radialDataInitializer) as RadialDataSO;
            if (!radialDataSO)
            {
                return false;
            }
            RadialData.Init(radialDataSO);
            return true;
        }
    }
}
