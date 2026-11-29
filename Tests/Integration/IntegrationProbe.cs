using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using HeadgearRules;
using Verse;
internal static class IntegrationProbe
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void Run(string[] args)
    {
        typeof(Prefs).GetField("data", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
            .SetValue(null, new PrefsData());
        string folder = Path.GetFullPath(".work/scribe-tests");
        Directory.CreateDirectory(folder);
        string legacy = Path.Combine(folder, "legacy.xml");
        File.WriteAllText(legacy, "<SettingsBlock><ModSettings Class=\"HeadgearRules.HeadgearRulesSettings\"><rules><keys><li>HatA</li><li>MissingMod.HatB</li></keys><values><li><bed>ShowBoth</bed><drafted>ShowHair</drafted></li><li><normal>HideBoth</normal></li></values></rules></ModSettings></SettingsBlock>");
        var legacyXml = System.Xml.Linq.XDocument.Load(legacy);
        legacyXml.Descendants("keys").Single().Add(new System.Xml.Linq.XElement("li", "HatC"));
        legacyXml.Descendants("values").Single().Add(new System.Xml.Linq.XElement("li", new System.Xml.Linq.XElement("bed", "ShowBoth")));
        legacyXml.Save(legacy);
        HeadgearRulesSettings Load(string path)
        {
            HeadgearRulesSettings value = null;
            Scribe.loader.InitLoading(path);
            Scribe_Deep.Look(ref value, "ModSettings");
            Scribe.loader.FinalizeLoading();
            if (value == null) throw new Exception("Settings not loaded");
            return value;
        }
        void Save(HeadgearRulesSettings value, string path)
        {
            Scribe.saver.InitSaving(path, "SettingsBlock");
            Scribe_Deep.Look(ref value, "ModSettings");
            Scribe.saver.FinalizeSaving();
        }
        int assertions = 0;
        void Check(bool ok, string message) { assertions++; if (!ok) throw new Exception(message); }
        var migrated = Load(legacy);
        Check(migrated.OrderedRules.Count == 3, "Explicit legacy choices migrated once");
        Check(migrated.OrderedRules[0].Headgear.SequenceEqual(new[] { "HatA", "HatC" }), "Equal legacy choices group their target hats");
        Check(migrated.OrderedRules[0].State == RuleState.Bed && !migrated.OrderedRules[0].HideHair && !migrated.OrderedRules[0].HideBeard, "Legacy show both");
        Check(migrated.OrderedRules[1].State == RuleState.Drafted && !migrated.OrderedRules[1].HideHair && migrated.OrderedRules[1].HideBeard, "Legacy show hair");
        Check(migrated.OrderedRules[2].Headgear.Contains("MissingMod.HatB") && migrated.OrderedRules[2].HideHair && migrated.OrderedRules[2].HideBeard, "Missing mod targets preserved");
        Check(migrated.OrderedRules.All(x => !x.HideHat) && migrated.Rules.Count == 0, "Migration preserves visible hats and clears legacy data");
        var visibleMethod = typeof(HeadgearRulesMod).Assembly.GetType("HeadgearRules.GearRendering")
            .GetMethod("Visible", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        bool Visible(PawnDrawParms parms, AppearanceRule rule) => (bool)visibleMethod.Invoke(null, new object[] { parms, rule });
        var draw = PawnDrawParms.Default;
        draw.bed = new RimWorld.Building_Bed { def = new ThingDef { building = new RimWorld.BuildingProperties { bed_showSleeperBody = false } } };
        Check(!Visible(draw, null), "Unconfigured hat keeps vanilla bed hiding");
        Check(Visible(draw, new AppearanceRule()), "Matched visible hat overrides bed hiding");
        Check(!Visible(draw, new AppearanceRule { HideHat = true }), "Hide hat checkbox works in bed");
        draw.bed = null;
        Check(!Visible(draw, new AppearanceRule { HideHat = true }), "Hide hat checkbox works out of bed");
        Check(Visible(draw, new AppearanceRule()), "Unchecked hat stays visible out of bed");
        draw.flags = PawnRenderFlags.None;
        Check(!Visible(draw, new AppearanceRule()), "Visibility rule respects game clothing/headgear flags");
        migrated.OrderedRules.Reverse();
        migrated.OrderedRules[0].HideHat = true;
        migrated.OrderedRules[0].Headgear.Add("HatA");
        string roundtrip = Path.Combine(folder, "roundtrip.xml");
        Save(migrated, roundtrip);
        var loaded = Load(roundtrip);
        Check(loaded.OrderedRules.Count == 3 && loaded.OrderedRules[0].HideHat, "Hat checkbox survives Scribe roundtrip");
        Check(loaded.OrderedRules[0].Headgear.SequenceEqual(new[] { "MissingMod.HatB", "HatA" }), "Multiple target hats persist");
        Check(loaded.OrderedRules[0].State == RuleState.Normal && loaded.OrderedRules[2].State == RuleState.Bed, "Order persists");
        loaded.OrderedRules.Clear();
        Save(loaded, roundtrip);
        Check(Load(roundtrip).OrderedRules.Count == 0, "Deleting all rules persists without remigration");
        var combinations = new HeadgearRulesSettings { EnableDetailedLogging = true };
        foreach (RuleState state in Enum.GetValues<RuleState>())
            for (int mask = 0; mask < 8; mask++)
                combinations.OrderedRules.Add(new AppearanceRule
                {
                    State = state,
                    HideHair = (mask & 1) != 0,
                    HideBeard = (mask & 2) != 0,
                    HideHat = (mask & 4) != 0,
                    Headgear = new System.Collections.Generic.List<string> { "HatA", "MissingMod.Hat" + mask }
                });
        combinations.OrderedRules.Reverse();
        string combinationsPath = Path.Combine(folder, "all-combinations.xml");
        Save(combinations, combinationsPath);
        var restored = Load(combinationsPath);
        Check(restored.EnableDetailedLogging, "Logging setting persists");
        Check(restored.OrderedRules.Count == 24, "All 24 state/mask combinations persist without merging or migration");
        for (int i = 0; i < combinations.OrderedRules.Count; i++)
        {
            var expected = combinations.OrderedRules[i];
            var actual = restored.OrderedRules[i];
            Check(actual.State == expected.State && actual.HideHair == expected.HideHair &&
                actual.HideBeard == expected.HideBeard && actual.HideHat == expected.HideHat &&
                actual.Headgear.SequenceEqual(expected.Headgear), $"Full rule and order persist at position {i}");
        }
        if (args.Length > 0)
        {
            var actual = Load(Path.GetFullPath(args[0]));
            Check(actual.OrderedRules.Count > 0, "User's existing legacy settings load and migrate");
            string copy = Path.Combine(folder, "user-roundtrip.xml");
            Save(actual, copy);
            var reloaded = Load(copy);
            Check(reloaded.OrderedRules.Count == actual.OrderedRules.Count, "User settings roundtrip without duplicate migration");
            string Snapshot(HeadgearRulesSettings value) => string.Join("|", value.OrderedRules.Select(rule =>
                $"{rule.State}:{rule.HideHair}:{rule.HideBeard}:{rule.HideHat}:{string.Join(',', rule.Headgear)}"));
            Check(Snapshot(actual) == Snapshot(reloaded), "User settings preserve all choices, targets and priority order");
        }
        var harmonyAssembly = System.Reflection.Assembly.Load("0Harmony");
        var harmonyType = harmonyAssembly.GetType("HarmonyLib.Harmony", true);
        var harmony = Activator.CreateInstance(harmonyType, "diablood.headgearrules.integration");
        harmonyType.GetMethod("PatchAll", new[] { typeof(System.Reflection.Assembly) })
            .Invoke(harmony, new object[] { typeof(HeadgearRulesMod).Assembly });
        var patched = (System.Collections.IEnumerable)harmonyType.GetMethod("GetPatchedMethods").Invoke(harmony, null);
        Check(patched.Cast<object>().Count() == 5, "Five runtime methods patched successfully against installed RimWorld");
        assertions += RenderPriorityProbe.Run();
        Console.WriteLine($"{assertions} integration assertions passed (Scribe, visibility and Harmony).");
    }
}
