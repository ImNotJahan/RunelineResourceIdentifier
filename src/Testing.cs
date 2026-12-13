using HarmonyLib;
using Modding.Core;

namespace ResourceRegistration
{
    public class Testing : IModEntry
    {
        public void OnLoad(ModInfo mod)
        {
            new Harmony(mod.id).PatchAll(typeof(Testing).Assembly);

            mod.Log("Patched mod summary through Harmony!");
        }
    }

    [HarmonyPatch(typeof(ModLoader), nameof(ModLoader.Summary))]
    static class SummaryPatch
    {
        static void Postfix(ref string __result) => __result += " (inj_resource_identifier says hello!)";
    }
}
