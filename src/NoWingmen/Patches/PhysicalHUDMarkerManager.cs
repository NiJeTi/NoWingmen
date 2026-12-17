using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using NuclearOption.PhysicalHUD;

namespace NoWingmen.Patches;

[SuppressMessage("ReSharper", "InconsistentNaming")]
[HarmonyPatch(typeof(PhysicalHUDMarkerManager), "SetupMarkerForUnit")]
internal static class PhysicalHUDMarkerManager_SetupMarkerForUnit
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    private static void Postfix(Unit unit, ref PhysicalHUDMarkerManager.MarkerInput __result)
    {
        if (Plugin.MissionState == null)
        {
            return;
        }

        if (__result.isSelected != 0)
        {
            return;
        }

        if (!Plugin.MissionState.MarkColorResolver.TryResolve(unit, out var color))
        {
            return;
        }

        var linear = color.linear;
        linear.a = color.a * __result.color.w;
        __result.color = linear;
    }
}