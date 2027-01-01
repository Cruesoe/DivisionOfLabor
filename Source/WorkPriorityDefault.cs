using System.Collections.Generic;
using RimWorld;
using Verse;

namespace DivisionOfLabor
{
    /// <summary>Turns on manual priorities when a new game starts (loaded games keep their setting), and gives a game that first loads with harvesting or surgery split off each pawn's Growing or Doctor priority for it.</summary>
    public class WorkPriorityDefault : GameComponent
    {
        public const string KeyedJobPriorities = "stampysakai.keyedpriorities";

        private bool harvestPrioritiesSet;
        private bool surgeonPrioritiesSet;

        // RimWorld instantiates game components with the owning Game.
        public WorkPriorityDefault(Game game)
        {
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref harvestPrioritiesSet, "harvestPrioritiesSet");
            Scribe_Values.Look(ref surgeonPrioritiesSet, "surgeonPrioritiesSet");
        }

        /// <summary>While a save loads, how many more of the optional work types there are than when it was saved; 0 once loaded.</summary>
        public static int WorkTypesAdded()
        {
            WorkPriorityDefault? component = Current.Game?.GetComponent<WorkPriorityDefault>();
            if (component == null)
            {
                return 0;
            }
            return Change(component.harvestPrioritiesSet, Harvest) + Change(component.surgeonPrioritiesSet, Surgeon);
        }

        private static int Change(bool wasSet, WorkTypeDef? workType)
        {
            return (workType != null ? 1 : 0) - (wasSet ? 1 : 0);
        }

        public override void StartedNewGame()
        {
            base.StartedNewGame();

            PlaySettings? settings = Current.Game?.playSettings;
            if (settings != null)
            {
                settings.useWorkPriorities = true;
            }
            harvestPrioritiesSet = Harvest != null;
            surgeonPrioritiesSet = Surgeon != null;
        }

        public override void LoadedGame()
        {
            base.LoadedGame();

            WorkTypeDef? harvest = Harvest;
            WorkTypeDef? surgeon = Surgeon;
            bool harvestWasSet = harvestPrioritiesSet;
            bool surgeonWasSet = surgeonPrioritiesSet;
            harvestPrioritiesSet = harvest != null;
            surgeonPrioritiesSet = surgeon != null;
            // The game saves priorities by position, and Surgeon comes after Harvest, so adding or removing Harvest misplaces both.
            // Keyed Job Priorities saves them by name instead.
            bool misplaced = surgeonWasSet && harvestWasSet != harvestPrioritiesSet && !ModsConfig.IsActive(KeyedJobPriorities);
            if (harvest != null && !harvestWasSet)
            {
                CopyPriorities(WorkTypeDefOf.Growing, harvest, misplaced);
            }
            if (surgeon != null && (!surgeonWasSet || misplaced))
            {
                CopyPriorities(WorkTypeDefOf.Doctor, surgeon, true);
            }
        }

        private static void CopyPriorities(WorkTypeDef from, WorkTypeDef to, bool overwrite)
        {
            PlaySettings settings = Find.PlaySettings;
            bool useWorkPriorities = settings.useWorkPriorities;
            // With manual priorities off, GetPriority shows every active work type as 3 rather than its stored value.
            settings.useWorkPriorities = true;
            try
            {
                foreach (Pawn pawn in new List<Pawn>(PawnsFinder.AllMapsWorldAndTemporary_Alive))
                {
                    Pawn_WorkSettings? work = pawn.workSettings;
                    if (pawn.Faction != Faction.OfPlayer || work == null || !work.EverWork || pawn.WorkTypeIsDisabled(to) || (!overwrite && work.GetPriority(to) != 0))
                    {
                        continue;
                    }
                    work.SetPriority(to, work.GetPriority(from));
                }
            }
            finally
            {
                settings.useWorkPriorities = useWorkPriorities;
            }
        }

        private static WorkTypeDef? Harvest => DefDatabase<WorkTypeDef>.GetNamedSilentFail("DOL_Harvest");

        private static WorkTypeDef? Surgeon => DefDatabase<WorkTypeDef>.GetNamedSilentFail("DOL_Surgeon");
    }
}
