using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace DivisionOfLabor.ColonyManagerRedux
{
    /// <summary>Colony Manager Redux shifts priorities in any save with one work type fewer than the game, taking its own trading work type as the missing one. This keeps them in place when the missing one is Harvest or Surgeon.</summary>
    [HarmonyPatch(typeof(Pawn_WorkSettings), nameof(Pawn_WorkSettings.ExposeData))]
    public static class Patch_Pawn_WorkSettings_ExposeData
    {
        // Set only between the two postfixes of one pawn's load.
        private static List<int>? loaded;

        public static bool Prepare()
        {
            return ModsConfig.IsActive("ilyvion.colonymanagerredux");
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.First)]
        public static void Capture(DefMap<WorkTypeDef, int>? ___priorities)
        {
            loaded = null;
            if (Scribe.mode != LoadSaveMode.LoadingVars || ___priorities == null || WorkPriorityDefault.WorkTypesAdded() <= 0)
            {
                return;
            }
            int? saved = Scribe.loader.curXmlParent?["priorities"]?["vals"]?.ChildNodes.Count;
            if (saved != ___priorities.Count - 1)
            {
                return;
            }
            loaded = new List<int>(___priorities.Count);
            for (int i = 0; i < ___priorities.Count; i++)
            {
                loaded.Add(___priorities[i]);
            }
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void Restore(DefMap<WorkTypeDef, int>? ___priorities)
        {
            if (loaded != null && ___priorities != null)
            {
                for (int i = 0; i < loaded.Count; i++)
                {
                    ___priorities[i] = loaded[i];
                }
            }
            loaded = null;
        }
    }
}
