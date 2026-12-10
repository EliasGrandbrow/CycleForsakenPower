using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(Player), "Update")]
    internal static class PowerInputPatch
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            var startGuardianPower = AccessTools.Method(typeof(Player), nameof(Player.StartGuardianPower));
            var calls = code.Where(instruction => instruction.Calls(startGuardianPower)).ToList();
            if (calls.Count != 1)
            {
                throw new InvalidOperationException(
                    "Expected exactly one power activation call in Player.Update; refusing to change input."
                );
            }

            // Preserve the bool return and the original instruction's labels and exception blocks.
            calls[0].opcode = OpCodes.Call;
            calls[0].operand = AccessTools.Method(typeof(PowerInputPatch), nameof(HandlePowerInput));
            return code;
        }

        private static bool HandlePowerInput(Player player)
        {
            var runtime = Plugin.Runtime;
            if (runtime == null)
            {
                return player.StartGuardianPower();
            }

            runtime.PowerInput.Begin(player);
            return false;
        }

        private static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer)
            {
                Plugin.Runtime?.PowerInput.Update(__instance);
            }
        }
    }
}
