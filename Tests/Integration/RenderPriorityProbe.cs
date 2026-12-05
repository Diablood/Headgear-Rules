using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using HeadgearRules;
using RimWorld;
using Verse;

internal static class RenderPriorityProbe
{
    private static Pawn blockedPawn;
    private static void TemporaryHeadgearVeto(PawnDrawParms parms, ref bool __result)
    {
        if (ReferenceEquals(parms.pawn, blockedPawn)) __result = false;
    }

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
        first.State = RuleState.Normal;
        first.HideBeard = true;
        settings.OrderedRules.Clear();
        settings.OrderedRules.Add(first);
        hatDef.apparel.bodyPartGroups = new List<BodyPartGroupDef> { BodyPartGroupDefOf.FullHead };
        Check(Flags() == 7UL, "Full helmet keeps vanilla eye hiding and configured hair/beard hiding");
        var allowed = typeof(HeadgearRulesMod).Assembly.GetType("HeadgearRules.GearRendering")
            .GetMethod("RulesAllowed", hiddenStatic);
        var bedDraw = PawnDrawParms.Default;
        bedDraw.pawn = pawn;
        bedDraw.bed = new Building_Bed { def = new ThingDef { building = new BuildingProperties { bed_showSleeperBody = false } } };
        Check(!PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(bedDraw), "Vanilla hides helmets in a covered bed");
        Check((bool)allowed.Invoke(null, new object[] { bedDraw }), "Bed hiding alone still allows explicit bed rules");
        var target = typeof(PawnRenderNodeWorker_Apparel_Head).GetMethod("HeadgearVisible");
        var veto = typeof(RenderPriorityProbe).GetMethod(nameof(TemporaryHeadgearVeto), hiddenStatic);
        var compatibility = new Harmony("diablood.headgearrules.visibility-probe");
        compatibility.Patch(target, postfix: new HarmonyMethod(veto));
        try
        {
            blockedPawn = pawn;
            Check(!(bool)allowed.Invoke(null, new object[] { bedDraw }), "External veto still wins when bed rules would normally apply");
            foreach (var flags in new[] { normalFlags, normalFlags | PawnRenderFlags.Portrait })
            {
                Check(Flags(flags) == 0UL, "External headgear veto restores hair, beard and eyes with clothing flags still enabled");
                Check(Flags(flags, 4UL) == 4UL, "External headgear veto preserves caller restrictions");
            }
            blockedPawn = null;
            Check(Flags() == 7UL, "Ending the temporary veto restores the helmet and hair/beard rules");
        }
        finally
        {
            blockedPawn = null;
            compatibility.Unpatch(target, veto);
        }

        // Exercise the real optional mod patch when installed, without a runtime mod dependency.
        string game = Environment.GetEnvironmentVariable("RIMWORLD_MANAGED_DIR") ?? @"D:\SteamLibrary\steamapps\common\RimWorld";
        string romancePath = Environment.GetEnvironmentVariable("ROTR_ASSEMBLY_PATH") ?? Path.GetFullPath(Path.Combine(game,
            "../../workshop/content/294100/2654432921/1.6/Assemblies/RomanceOnTheRim.dll"));
        if (File.Exists(romancePath))
        {
            var romancePatch = Assembly.LoadFrom(romancePath).GetType("RomanceOnTheRim.HarmonyPatch_HeadgearVisible", true);
            var hideHelmet = romancePatch.GetMethod("HideHelmet");
            compatibility.Patch(target, postfix: new HarmonyMethod(hideHelmet));
            try
            {
                romancePatch.GetMethod("Block").Invoke(null, new object[] { pawn });
                Check(Flags() == 0UL, "Real Romance On The Rim kissing patch restores hair, beard and eyes");
                Check(Flags(null, 4UL) == 4UL, "Real kissing patch preserves caller restrictions");
                romancePatch.GetMethod("UnBlock").Invoke(null, new object[] { pawn });
                Check(Flags() == 7UL, "Ending the real kissing block reapplies helmet rules");
            }
            finally
            {
                romancePatch.GetMethod("UnBlock").Invoke(null, new object[] { pawn });
                compatibility.Unpatch(target, hideHelmet);
            }
            Console.WriteLine("Romance On The Rim compatibility probe passed against installed mod.");
        }
        return checks;
    }
}
