using System;
using HarmonyLib;
using UnityEngine;

namespace UniversalStorage2
{
    // USAdvancedScience hides these stock methods with "new", so callers holding a
    // ModuleScienceExperiment reference (such as [x] Science) would otherwise skip ours.
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public class USHarmonyPatches : MonoBehaviour
    {
        private void Awake()
        {
            new Harmony("UniversalStorage2").PatchAll(typeof(USHarmonyPatches).Assembly);
        }
    }

    [HarmonyPatch(typeof(ModuleScienceExperiment), "DeployExperiment", new Type[0])]
    internal static class USDeployExperimentPatch
    {
        private static bool Prefix(ModuleScienceExperiment __instance)
        {
            USAdvancedScience science = __instance as USAdvancedScience;

            if (science == null)
                return true;

            science.GatherScienceData();
            return false;
        }
    }

    [HarmonyPatch(typeof(ModuleScienceExperiment), "GetScienceCount", new Type[0])]
    internal static class USGetScienceCountPatch
    {
        private static bool Prefix(ModuleScienceExperiment __instance, ref int __result)
        {
            USAdvancedScience science = __instance as USAdvancedScience;

            if (science == null)
                return true;

            __result = science.GetScienceCount();
            return false;
        }
    }
}
