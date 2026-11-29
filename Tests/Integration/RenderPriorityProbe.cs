using System;
using System.Collections.Generic;
using System.Reflection;
using HeadgearRules;
using RimWorld;
using Verse;

internal static class RenderPriorityProbe
{
    internal static int Run()
    {
        const BindingFlags hiddenStatic = BindingFlags.Static | BindingFlags.NonPublic;
        var binding = typeof(DefOfHelper).GetField("bindingNow", hiddenStatic);
        binding.SetValue(null, true);
        try
        {
            foreach (var entry in new[] { ("None", 0UL), ("Hair", 1UL), ("Beard", 2UL), ("Eyes", 4UL), ("Tattoos", 8UL) })
            {
                var flag = new RenderSkipFlagDef { defName = entry.Item1 };
                typeof(RenderSkipFlagDef).GetField("mask", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(flag, entry.Item2);
                typeof(RenderSkipFlagDefOf).GetField(entry.Item1).SetValue(null, flag);
            }
            ApparelLayerDefOf.Overhead = new ApparelLayerDef { defName = "Overhead" };
            ApparelLayerDefOf.EyeCover = new ApparelLayerDef { defName = "EyeCover" };
            BodyPartGroupDefOf.UpperHead = new BodyPartGroupDef { defName = "UpperHead" };
            BodyPartGroupDefOf.FullHead = new BodyPartGroupDef { defName = "FullHead" };
            BodyPartGroupDefOf.Eyes = new BodyPartGroupDef { defName = "Eyes" };
            PawnRenderNodeTagDefOf.ApparelHead = new PawnRenderNodeTagDef { defName = "ApparelHead" };
        }
        finally { binding.SetValue(null, false); }
        var pawn = new Pawn { def = new ThingDef { defName = "ProbeHuman", race = new RaceProperties { intelligence = Intelligence.Humanlike } } };
        pawn.apparel = new Pawn_ApparelTracker(pawn);
        pawn.drafter = new Pawn_DraftController(pawn);
        typeof(Pawn_DraftController).GetField("draftedInt", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pawn.drafter, true);
        var hatDef = new ThingDef { defName = "ProbeHat", apparel = new ApparelProperties
        {
            layers = new List<ApparelLayerDef> { ApparelLayerDefOf.Overhead },
            bodyPartGroups = new List<BodyPartGroupDef> { BodyPartGroupDefOf.UpperHead }
        } };
        var hat = new Apparel { def = hatDef };
        pawn.apparel.WornApparel.Add(hat);
        var settings = new HeadgearRulesSettings();
        var first = new AppearanceRule { State = RuleState.Drafted, HideHair = true, Headgear = new List<string> { "ProbeHat" } };
        var second = new AppearanceRule { State = RuleState.Drafted, HideBeard = true, HideHat = true, Headgear = new List<string> { "ProbeHat" } };
        settings.OrderedRules.Add(first);
        settings.OrderedRules.Add(second);
        typeof(HeadgearRulesMod).GetField("<Settings>k__BackingField", hiddenStatic).SetValue(null, settings);
        var tree = new PawnRenderTree(pawn);
        var adjust = typeof(PawnRenderTree).GetMethod("AdjustParms", BindingFlags.Instance | BindingFlags.NonPublic);
        ulong Flags(PawnRenderFlags? flags = null, ulong skipFlags = 0)
        {
            var draw = PawnDrawParms.Default; draw.pawn = pawn;
            if (flags.HasValue) draw.flags = flags.Value;
            draw.skipFlags = skipFlags;
            var args = new object[] { draw };
            adjust.Invoke(tree, args);
            return ((PawnDrawParms)args[0]).skipFlags;
        }
        int checks = 0;
        void Check(bool ok, string message) { checks++; if (!ok) throw new Exception(message); }
        Check(Flags() == 1UL, "Drafted top rule hides only hair in the actual patched render method");
        settings.OrderedRules.RemoveAt(1); settings.OrderedRules.Insert(0, second);
        Check(Flags() == 2UL, "Moving the second drafted rule to the top changes the actual render flags to beard only");
        settings.OrderedRules.Reverse();
        Check(Flags() == 1UL, "Moving it back restores the actual hair flags");
        var normalFlags = PawnDrawParms.Default.flags;
        foreach (var suppressed in new[] { PawnRenderFlags.Headgear, PawnRenderFlags.Clothes,
            PawnRenderFlags.Headgear | PawnRenderFlags.Clothes })
        {
            foreach (bool portrait in new[] { false, true })
            {
                var flags = (normalFlags & ~suppressed) | (portrait ? PawnRenderFlags.Portrait : PawnRenderFlags.None);
                var savedRules = new List<AppearanceRule>(settings.OrderedRules);
                settings.OrderedRules.Clear();
                ulong vanilla = Flags(flags, 4UL);
                settings.OrderedRules.AddRange(savedRules);
                Check(Flags(flags, 4UL) == vanilla, "Suppressed gear preserves vanilla and caller flags, map or portrait: " + suppressed);
                settings.OrderedRules.Reverse();
                Check(Flags(flags, 4UL) == vanilla, "Suppressed gear also bypasses a hide-hat/beard rule: " + suppressed);
                settings.OrderedRules.Reverse();
                Check(Flags() == 1UL, "Restoring gear immediately reapplies the hair rule after " + suppressed);
            }
        }
        typeof(Pawn_DraftController).GetField("draftedInt", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pawn.drafter, false);
        settings.OrderedRules.Reverse();
        Check(Flags() == 1UL, "Undrafted pawn ignores both drafted rules and keeps vanilla hair hiding");
        return checks;
    }
}
