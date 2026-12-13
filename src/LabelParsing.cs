using HarmonyLib;
using Modding.Core;
using Assembler.VM.Core;
using System;
using System.Collections.Generic;

namespace INJResourceIdentifier
{
    public class LabelParsing : IModEntry
    {
        public void OnLoad(ModInfo mod)
        {
            new Harmony(mod.id).PatchAll(typeof(LabelParsing).Assembly);
        }
    }

    [HarmonyPatch(typeof(Parser), "ParseNumber")]
    static class SummaryPatch
    {
        // Kinda fucked, but basically in order to add in our resource labels to the machine, we
        // hook into its parsing code using Harmony, and basically give it an extra step at the
        // end where we allow it to try and get a label's value from our resource label collection.
        public static Exception? Finalizer(
            Exception?                    __exception,
            string                        text,
            Dictionary<string, Operation> ___opcodes,
            ref object                    __result
        )
        {
            // exeception being null means a label/constant was already correctly identified
            if (__exception is null)                               return null;
            // if we don't even have the module installed, don't check for resource labels
            if (!___opcodes.ContainsKey("IDENTIFY"))               return __exception;
            // if the text isn't a resource label, still should fail
            if (!ResourceIdentifier.TryGetLabel(text, out int id)) return __exception;

            // found resource ID matching text, so we return its int mapping
            __result = id;

            // return null, as in no exception occurred, since a label matching text was found in this case
            return null;
        }
    }
}
