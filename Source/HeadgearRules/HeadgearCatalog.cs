using RimWorld;
using Verse;

namespace HeadgearRules
{
    internal static class HeadgearCatalog
    {
        internal static bool Includes(ThingDef def)
        {
            var apparel = def?.apparel;
            if (apparel == null) return false;
            if (apparel.LastLayer == ApparelLayerDefOf.Overhead || apparel.LastLayer == ApparelLayerDefOf.EyeCover ||
                apparel.parentTagDef == PawnRenderNodeTagDefOf.ApparelHead) return true;
            if (apparel.bodyPartGroups != null)
                foreach (var group in apparel.bodyPartGroups)
                    if (group == BodyPartGroupDefOf.FullHead || group == BodyPartGroupDefOf.UpperHead ||
                        group == BodyPartGroupDefOf.Eyes) return true;
            if (apparel.renderSkipFlags != null)
                foreach (var flag in apparel.renderSkipFlags)
                    if (flag == RenderSkipFlagDefOf.Hair || flag == RenderSkipFlagDefOf.Beard) return true;
            return false;
        }
    }
}
