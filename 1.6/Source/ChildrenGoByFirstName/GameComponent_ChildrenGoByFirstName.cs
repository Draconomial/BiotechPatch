using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace BiotechPatch.ChildrenGoByFirstName
{
    public class GameComponent_ChildrenGoByFirstName : GameComponent
    {
        private Queue<NameTriple> namesToSearch = new Queue<NameTriple>();

        public GameComponent_ChildrenGoByFirstName() { }

        public GameComponent_ChildrenGoByFirstName(Game _) { }

        public void SchedulePawnSearch(NameTriple nameTriple)
        {
            if (!namesToSearch.Any(queuedName => ReferenceEquals(queuedName, nameTriple)))
            {
                namesToSearch.Enqueue(nameTriple);
            }
        }

        public override void GameComponentUpdate()
        {
            if (namesToSearch.TryDequeue(out NameTriple nameToSearch))
            {
                Pawn pawn = PawnsFinder.All_AliveOrDead.FirstOrDefault(p => ReferenceEquals(p.Name, nameToSearch));
                if (pawn != null || Scribe.mode == LoadSaveMode.Inactive)
                {
                    NameUtility.CachePawn(nameToSearch, pawn);
                }
            }
        }
    }
}
