using System.Collections.Generic;
using RimWorld;
using Verse;

namespace DivisionOfLabor
{
    /// <summary>Turns on manual priorities when a new game starts (loaded games keep their setting), and gives a game that first loads with harvesting split off each pawn's Growing priority for it.</summary>
    public class WorkPriorityDefault : GameComponent
    {
        private bool harvestPrioritiesSet;

        // RimWorld instantiates game components with the owning Game.
        public WorkPriorityDefault(Game game)
        {
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref harvestPrioritiesSet, "harvestPrioritiesSet");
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
        }

        public override void LoadedGame()
        {
            base.LoadedGame();

            WorkTypeDef? harvest = Harvest;
            if (harvest == null)
            {
                harvestPrioritiesSet = false;
                return;
            }
            if (harvestPrioritiesSet)
            {
                return;
            }
            harvestPrioritiesSet = true;
            PlaySettings settings = Find.PlaySettings;
            bool useWorkPriorities = settings.useWorkPriorities;
            // With manual priorities off, GetPriority shows every active work type as 3 rather than its stored value.
            settings.useWorkPriorities = true;
            try
            {
                foreach (Pawn pawn in new List<Pawn>(PawnsFinder.AllMapsWorldAndTemporary_Alive))
                {
                    Pawn_WorkSettings? work = pawn.workSettings;
                    if (pawn.Faction != Faction.OfPlayer || work == null || !work.EverWork || pawn.WorkTypeIsDisabled(harvest) || work.GetPriority(harvest) != 0)
                    {
                        continue;
                    }
                    work.SetPriority(harvest, work.GetPriority(WorkTypeDefOf.Growing));
                }
            }
            finally
            {
                settings.useWorkPriorities = useWorkPriorities;
            }
        }

        private static WorkTypeDef? Harvest => DefDatabase<WorkTypeDef>.GetNamedSilentFail("DOL_Harvest");
    }
}
