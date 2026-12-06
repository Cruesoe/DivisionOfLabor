using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace DivisionOfLabor.SearchAndRescue
{
    /// <summary>Falls back to each job's own work type (Doctor or Nurse) instead of Field Rescue.</summary>
    [HarmonyPatch]
    public static class Patch_Compatibility_DetailedWorkPriority
    {
        private static MethodBase? target;

        public static bool Prepare()
        {
            target = FieldRescue.CompatibilityMethod("DetailedWorkPriority", typeof(Pawn), typeof(WorkGiverDef), typeof(WorkTypeDef));
            return target != null;
        }

        public static MethodBase TargetMethod()
        {
            return target!;
        }

        public static void Prefix(WorkGiverDef __1, ref WorkTypeDef __2)
        {
            if (__2 == null || __2 != FieldRescue.Def)
            {
                return;
            }
            WorkTypeDef? own = __1?.workType;
            __2 = own != null && own != FieldRescue.Def ? own : WorkTypeDefOf.Doctor;
        }
    }
}
