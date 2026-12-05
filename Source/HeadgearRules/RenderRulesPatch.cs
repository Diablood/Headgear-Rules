using HarmonyLib;
using RimWorld;
using Verse;

namespace HeadgearRules
{
    internal static class GearRendering
    {
        internal static bool RulesAllowed(PawnDrawParms parms)
        {
            if (parms.Statue) return false;
            // Ignore only vanilla bed hiding, which our bed rules may override.
            // Consult the game's patched predicate so temporary mod vetoes (e.g. kissing),
            // clothing flags and portrait preferences also suspend hair/beard rules.
            parms.bed = null;
            return PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(parms);
        }

        internal static AppearanceRule RuleFor(Pawn pawn, ThingDef def)
        {
            if (pawn?.RaceProps.Humanlike != true || !HeadgearCatalog.Includes(def)) return null;
            var rules = HeadgearRulesMod.Settings?.OrderedRules;
            int index = OrderedRuleEngine.Find(rules, def.defName, pawn.InBed(), pawn.Drafted);
            return index < 0 ? null : rules[index];
        }

        internal static bool Visible(PawnDrawParms parms, AppearanceRule rule)
        {
            if (rule?.HideHat == true) return false;
            // Matched rules may keep specific hats visible in bed. Other game flags still apply.
            if (rule != null) parms.bed = null;
            return PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(parms);
        }

        internal static void AddSkipFlags(Apparel item, Rot4 facing, ref ulong flags)
        {
            var apparel = item.def.apparel;
            if (apparel.renderSkipFlags != null)
            {
                foreach (var flag in apparel.renderSkipFlags)
                    if (flag != RenderSkipFlagDefOf.None) flags |= flag;
            }
            else
            {
                if (apparel.bodyPartGroups.Contains(BodyPartGroupDefOf.UpperHead)) flags |= RenderSkipFlagDefOf.Hair;
                if (apparel.bodyPartGroups.Contains(BodyPartGroupDefOf.FullHead))
                {
                    flags |= RenderSkipFlagDefOf.Hair;
                    flags |= RenderSkipFlagDefOf.Beard;
                    flags |= RenderSkipFlagDefOf.Eyes;
                }
            }
            if (apparel.forceEyesVisibleForRotations.Contains(facing.AsInt)) flags &= ~(ulong)RenderSkipFlagDefOf.Eyes;
        }
    }

    [HarmonyPatch(typeof(PawnRenderTree), "AdjustParms")]
    internal static class RenderRulesPatch
    {
        private static void Prefix(ref PawnDrawParms parms, out ulong __state) => __state = parms.skipFlags;

        private static void Postfix(ref PawnDrawParms parms, ulong __state)
        {
            var pawn = parms.pawn;
            var rules = HeadgearRulesMod.Settings?.OrderedRules;
            if (!GearRendering.RulesAllowed(parms) || pawn?.RaceProps.Humanlike != true || pawn.apparel == null || rules == null || rules.Count == 0) return;
            bool inBed = pawn.InBed(), drafted = pawn.Drafted;
            int winner = int.MaxValue;
            foreach (var item in pawn.apparel.WornApparel)
            {
                int index = HeadgearCatalog.Includes(item.def) ? OrderedRuleEngine.Find(rules, item.def.defName, inBed, drafted) : -1;
                if (index >= 0 && index < winner) winner = index;
            }
            // No rule for this state and worn gear: preserve the complete vanilla result.
            if (winner == int.MaxValue) return;
            bool originallyVisible = PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(parms);
            ulong originalGearFlags = 0, visibleGearFlags = 0;
            foreach (var item in pawn.apparel.WornApparel)
            {
                int index = HeadgearCatalog.Includes(item.def) ? OrderedRuleEngine.Find(rules, item.def.defName, inBed, drafted) : -1;
                var rule = index < 0 ? null : rules[index];
                if (originallyVisible) GearRendering.AddSkipFlags(item, parms.facing, ref originalGearFlags);
                if (GearRendering.Visible(parms, rule)) GearRendering.AddSkipFlags(item, parms.facing, ref visibleGearFlags);
            }
            // Hidden gear no longer hides eyes or other parts. Keep caller and gene restrictions.
            parms.skipFlags = (parms.skipFlags & ~originalGearFlags) | visibleGearFlags | __state;
            if (pawn.genes != null && !pawn.genes.TattoosVisible) parms.skipFlags |= RenderSkipFlagDefOf.Tattoos;
            ulong mask = (ulong)RenderSkipFlagDefOf.Hair | (ulong)RenderSkipFlagDefOf.Beard;
            parms.skipFlags = (parms.skipFlags & ~mask) | (__state & mask);
            // Hair/beard are shared by the pawn: the highest matching worn rule decides both.
            if (rules[winner].HideHair) parms.skipFlags |= RenderSkipFlagDefOf.Hair;
            if (rules[winner].HideBeard) parms.skipFlags |= RenderSkipFlagDefOf.Beard;
        }
    }

    [HarmonyPatch(typeof(PawnRenderNodeWorker), nameof(PawnRenderNodeWorker.CanDrawNow))]
    internal static class HideGearPatch
    {
        private static bool Prefix(PawnRenderNode node, PawnDrawParms parms, ref bool __result)
        {
            if (!GearRendering.RulesAllowed(parms) || node.apparel == null || GearRendering.RuleFor(parms.pawn, node.apparel.def)?.HideHat != true) return true;
            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(PawnRenderNodeWorker_Apparel_Head), nameof(PawnRenderNodeWorker_Apparel_Head.CanDrawNow))]
    internal static class ShowGearInBedPatch
    {
        private static void Prefix(PawnRenderNode n, ref PawnDrawParms parms)
        {
            if (!GearRendering.RulesAllowed(parms) || n.apparel == null) return;
            var rule = GearRendering.RuleFor(parms.pawn, n.apparel.def);
            if (rule != null && !rule.HideHat) parms.bed = null;
        }
    }
}
