using System;
using BepInEx;
using HarmonyLib;

namespace NitroxNoFoodDecay
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInProcess("Subnautica.exe")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.subnautica.nitroxnofooddecay";
        public const string PluginName = "Nitrox No Food Decay";
        public const string PluginVersion = "1.0.0";

        private void Awake()
        {
            try
            {
                Harmony harmony = new Harmony(PluginGuid);
                harmony.PatchAll(typeof(Plugin).Assembly);
                Logger.LogInfo(PluginName + " " + PluginVersion + " loaded. Food decay is disabled.");
            }
            catch (Exception exception)
            {
                Logger.LogError("Failed to apply food-decay patches: " + exception);
                throw;
            }
        }
    }

    [HarmonyPatch(typeof(Eatable))]
    internal static class EatablePatches
    {
        [HarmonyPatch("Awake")]
        [HarmonyPostfix]
        private static void AwakePostfix(Eatable __instance)
        {
            PreventDecay(__instance);
        }

        [HarmonyPatch("GetFoodValue")]
        [HarmonyPostfix]
        private static void GetFoodValuePostfix(Eatable __instance, ref float __result)
        {
            PreventDecay(__instance);
            __result = __instance.foodValue;
        }

        [HarmonyPatch("GetWaterValue")]
        [HarmonyPostfix]
        private static void GetWaterValuePostfix(Eatable __instance, ref float __result)
        {
            PreventDecay(__instance);
            __result = __instance.waterValue;
        }

        [HarmonyPatch("SetDecomposes")]
        [HarmonyPrefix]
        private static void SetDecomposesPrefix(ref bool value)
        {
            value = false;
        }

        [HarmonyPatch("IsRotten")]
        [HarmonyPostfix]
        private static void IsRottenPostfix(Eatable __instance, ref bool __result)
        {
            PreventDecay(__instance);
            __result = false;
        }

        private static void PreventDecay(Eatable eatable)
        {
            if (eatable == null)
            {
                return;
            }

            eatable.decomposes = false;
            eatable.kDecayRate = 0f;

            DayNightCycle cycle = DayNightCycle.main;
            eatable.timeDecayStart = cycle == null ? 0f : cycle.timePassedAsFloat;
        }
    }
}
