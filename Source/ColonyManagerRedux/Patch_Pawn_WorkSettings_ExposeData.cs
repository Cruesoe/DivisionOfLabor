using System;
using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using RimWorld;
using Verse;

namespace DivisionOfLabor.ColonyManagerRedux
{
    /// <summary>Colony Manager Redux shifts priorities in any save with one work type fewer than the game, taking its own trading work type as the missing one. This keeps them in place when the missing one is Harvest or Surgeon, or when Keyed Job Priorities has already matched them by name.</summary>
    [HarmonyPatch(typeof(Pawn_WorkSettings), nameof(Pawn_WorkSettings.ExposeData))]
    public static class Patch_Pawn_WorkSettings_ExposeData
    {
        // Set only between the two postfixes of one pawn's load.
        private static List<int>? loaded;

        private static bool keyedActive;

        public static bool Prepare()
        {
            keyedActive = ModsConfig.IsActive(WorkPriorityDefault.KeyedJobPriorities);
            return ModsConfig.IsActive("ilyvion.colonymanagerredux");
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.First)]
        public static void Capture(DefMap<WorkTypeDef, int>? ___priorities)
        {
            loaded = null;
            if (Scribe.mode != LoadSaveMode.LoadingVars || ___priorities == null)
            {
                return;
            }
            XmlElement? saved = Scribe.loader.curXmlParent?["priorities"];
            if (saved?["vals"]?.ChildNodes.Count != ___priorities.Count - 1)
            {
                return;
            }
            bool keyed = keyedActive && saved.GetAttribute("IsKeyed").Equals("true", StringComparison.OrdinalIgnoreCase);
            if (!keyed && WorkPriorityDefault.WorkTypesAdded() <= 0)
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
