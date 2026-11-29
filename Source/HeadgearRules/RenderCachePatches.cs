using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HeadgearRules
{
    internal static class RenderContextCache
    {
        private sealed class Context
        {
            internal bool Initialized, InBed, Drafted;
            internal int Revision;
        }
        private static readonly ConditionalWeakTable<Pawn, Context> mapContexts = new();
        private static readonly ConditionalWeakTable<Pawn, Context> portraitContexts = new();
        internal static bool Changed(Pawn pawn, bool portrait)
        {
            if (pawn?.RaceProps.Humanlike != true || HeadgearRulesMod.Settings == null) return false;
            var context = (portrait ? portraitContexts : mapContexts).GetValue(pawn, _ => new Context());
            bool inBed = pawn.InBed(), drafted = pawn.Drafted;
            int revision = HeadgearRulesMod.SettingsRevision;
            bool changed = !context.Initialized || context.InBed != inBed || context.Drafted != drafted || context.Revision != revision;
            context.Initialized = true;
            context.InBed = inBed;
            context.Drafted = drafted;
            context.Revision = revision;
            if (changed && pawn.Drawer?.renderer?.renderTree?.rootNode != null)
                pawn.Drawer.renderer.renderTree.rootNode.requestRecache = true;
            return changed;
        }
    }
    [HarmonyPatch(typeof(PawnRenderer), "ParallelGetPreRenderResults")]
    internal static class MapContextPatch
    {
        private static void Prefix(Pawn ___pawn)
        {
            if (RenderContextCache.Changed(___pawn, false)) GlobalTextureAtlasManager.TryMarkPawnFrameSetDirty(___pawn);
        }
    }
    [HarmonyPatch(typeof(PortraitsCache), nameof(PortraitsCache.Get))]
    internal static class PortraitContextPatch
    {
        private static void Prefix(Pawn pawn)
        {
            if (RenderContextCache.Changed(pawn, true)) PortraitsCache.SetDirty(pawn);
        }
    }
}
