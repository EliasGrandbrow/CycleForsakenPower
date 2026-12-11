using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.IsAreaReady))]
    // [todo] Remove this read-only diagnostic after identifying the death-during-selection respawn stall.
    internal static class RespawnDiagnosticsPatch
    {
        private static readonly Func<ZNetScene, ZDO, bool> _isPrefabZDOValid = AccessTools.MethodDelegate<Func<ZNetScene, ZDO, bool>>(
            AccessTools.Method(typeof(ZNetScene), "IsPrefabZDOValid")
        );
        private static float _waitingSince = -1f;
        private static float _lastReportAt;
        private static bool _failed;

        private static void Postfix(ZNetScene __instance, Vector3 __0, bool __result)
        {
            if (_failed || Player.m_localPlayer || __result)
            {
                _waitingSince = -1f;
                return;
            }

            var now = Time.realtimeSinceStartup;
            if (_waitingSince < 0f)
            {
                _waitingSince = now;
                _lastReportAt = now;
                return;
            }
            if (now - _lastReportAt < 10f)
            {
                return;
            }
            _lastReportAt = now;

            try
            {
                var zone = ZoneSystem.GetZone(__0);
                var zoneLoaded = ZoneSystem.instance.IsZoneLoaded(zone);
                var objects = new List<ZDO>();
                ZDOMan.instance.FindSectorObjects(zone, new SimulationDistance(1, 0, false), objects, null);
                var missingObjects = new List<string>();
                var missingCount = 0;
                foreach (var zdo in objects)
                {
                    if (!_isPrefabZDOValid(__instance, zdo) || __instance.FindInstance(zdo))
                    {
                        continue;
                    }
                    missingCount++;
                    if (missingObjects.Count < 8)
                    {
                        var prefab = __instance.GetPrefab(zdo.GetPrefab());
                        missingObjects.Add((prefab ? prefab.name : "unknown prefab") + " (" + zdo.m_uid + ")");
                    }
                }
                Debug.LogWarning(
                    "[ForsakenPowerWheel respawn diagnostics] Waiting "
                        + (now - _waitingSince).ToString("F1")
                        + "s at "
                        + __0
                        + "; zone loaded="
                        + zoneLoaded
                        + "; missing network instances="
                        + missingCount
                        + "; first missing="
                        + string.Join(", ", missingObjects)
                );
            }
            catch (Exception exception)
            {
                _failed = true;
                Debug.LogWarning("[ForsakenPowerWheel respawn diagnostics] Diagnostic disabled: " + exception);
            }
        }
    }
}
