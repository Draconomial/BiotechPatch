using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Verse;

namespace BiotechPatch.ChildrenGoByFirstName
{
    public static class NameUtility
    {
        // Different pawns can have identical names, including their nicknames.
        private static readonly Dictionary<NameTriple, Pawn> names =
            new Dictionary<NameTriple, Pawn>(new NameReferenceComparer());

        public static Pawn GetPawn(this NameTriple nameTriple)
        {
            if (Current.Game == null)
            {
                return null;
            }
            if (names.TryGetValue(nameTriple, out Pawn pawn))
            {
                return pawn;
            }

            Current.Game.GetComponent<GameComponent_ChildrenGoByFirstName>()?.SchedulePawnSearch(nameTriple);
            return null;
        }

        internal static void CachePawn(NameTriple name, Pawn pawn)
        {
            names[name] = pawn;
        }

        public static void ClearCache()
        {
            names.Clear();
        }

        private sealed class NameReferenceComparer : IEqualityComparer<NameTriple>
        {
            public bool Equals(NameTriple x, NameTriple y) => ReferenceEquals(x, y);

            public int GetHashCode(NameTriple name) => RuntimeHelpers.GetHashCode(name);
        }
    }
}
