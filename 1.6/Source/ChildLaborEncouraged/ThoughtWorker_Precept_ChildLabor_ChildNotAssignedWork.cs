using RimWorld;
using Verse;

namespace BiotechPatch.ChildLaborEncouraged
{
    public class ThoughtWorker_Precept_ChildLabor_ChildNotAssignedWork : ThoughtWorker_Precept
    {
        protected override ThoughtState ShouldHaveThought(Pawn p)
        {
            Map map = p.MapHeld;
            if (!ModsConfig.IdeologyActive || !ModsConfig.BiotechActive || map == null)
            {
                return ThoughtState.Inactive;
            }

            foreach (Pawn pawn in map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer))
            {
                if (pawn.RaceProps.Humanlike && pawn.DevelopmentalStage.Child() && pawn.timetable != null
                    && !HasConsecutiveWorkHours(pawn.timetable))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasConsecutiveWorkHours(Pawn_TimetableTracker timetable)
        {
            const int hoursPerDay = 24;
            const int requiredWorkHours = 4;
            int consecutive = 0;

            // Read the first three hours again to include work blocks that cross midnight.
            for (int hour = 0; hour < hoursPerDay + requiredWorkHours - 1; hour++)
            {
                consecutive = timetable.times[hour % hoursPerDay] == TimeAssignmentDefOf.Work
                    ? consecutive + 1
                    : 0;
                if (consecutive == requiredWorkHours)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
