using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace BiotechPatch.GeneTraitsDontCancelIdentical
{
    [HarmonyPatch(typeof(TraitSet))]
    [HarmonyPatch("RecalculateSuppression")]
    public static class Patch_TraitSet
    {
        [ThreadStatic]
        private static HashSet<TraitSet> updating;

        public static void Postfix(TraitSet __instance, Pawn ___pawn)
        {
            if (!BiotechPatchSettings.GeneTraitsDontCancelIdentical || ___pawn.genes == null)
            {
                return;
            }

            // GainTrait recalculates suppression itself. Skip only our nested repair for this pawn.
            if (updating == null)
            {
                updating = new HashSet<TraitSet>();
            }
            if (!updating.Add(__instance))
            {
                return;
            }

            try
            {
                var genes = ___pawn.genes.GenesListForReading;
                foreach (Gene gene in genes.Where(g => g.Active && g.def.forcedTraits != null))
                {
                    foreach (GeneticTraitData data in gene.def.forcedTraits)
                    {
                        // An explicit gene veto still wins, even if another active gene grants the trait.
                        if (genes.Any(g => g.Active && g.def.suppressedTraits?.Any(
                            suppressed => suppressed.def == data.def && suppressed.degree == data.degree) == true))
                        {
                            continue;
                        }

                        Trait trait = __instance.allTraits.FirstOrDefault(t => t.def == data.def && t.Degree == data.degree);
                        if (trait == null)
                        {
                            __instance.GainTrait(new Trait(data.def, data.degree) { sourceGene = gene }, true);
                        }
                        else if (trait.sourceGene?.Overridden == true)
                        {
                            // Reassociate the inherited trait without disturbing a separate trait conflict.
                            trait.sourceGene = gene;
                            trait.suppressedByGene = null;
                        }
                    }
                }
            }
            finally
            {
                updating.Remove(__instance);
            }
        }
    }
}
