using System;
using System.Collections.Generic;
using HeadgearRules;
int assertions = 0;
void Check(bool value, string scenario) { assertions++; if (!value) throw new Exception(scenario); }
AppearanceRule Rule(RuleState state, params string[] targets) => new AppearanceRule { State = state, Headgear = new List<string>(targets) };
var bed = Rule(RuleState.Bed, "hat", "helmet");
bed.HideHat = true;
var draft = Rule(RuleState.Drafted, "hat");
draft.HideHair = true;
var normal = Rule(RuleState.Normal, "hat");
normal.HideBeard = true;
var rules = new List<AppearanceRule> { bed, draft, normal };
Check(OrderedRuleEngine.Find(rules, "hat", true, false) == 0, "Bed rule");
Check(OrderedRuleEngine.Find(rules, "hat", false, true) == 1, "Drafted rule");
Check(OrderedRuleEngine.Find(rules, "hat", false, false) == 2, "Default applies during normal activity");
Check(OrderedRuleEngine.Find(rules, "other", true, false) == -1, "Untargeted item unchanged");
Check(OrderedRuleEngine.Find(rules, "helmet", true, false) == 0, "Multiple hats in one rule");
Check(OrderedRuleEngine.Find(rules, "helmet", false, false) == -1, "No match in another state");
Check(OrderedRuleEngine.Find(rules, "hat", true, true) == 0, "Bed defines the state even when drafted");
rules.Reverse();
Check(OrderedRuleEngine.Find(rules, "hat", true, true) == 0, "Higher default rule has priority even in bed");
foreach (RuleState absent in Enum.GetValues<RuleState>())
{
    var others = new List<AppearanceRule>();
    foreach (RuleState state in Enum.GetValues<RuleState>())
        if (state != absent && state != RuleState.Normal) others.Add(Rule(state, "hat"));
    bool inBed = absent == RuleState.Bed, drafted = absent == RuleState.Drafted;
    Check(OrderedRuleEngine.Find(others, "hat", inBed, drafted) == -1, $"No {absent} rule: vanilla, not another state");
    others.Reverse();
    Check(OrderedRuleEngine.Find(others, "hat", inBed, drafted) == -1, $"No {absent} rule: order cannot defeat fallback");
    others.Add(Rule(absent, "other"));
    Check(OrderedRuleEngine.Find(others, "hat", inBed, drafted) == -1, $"No {absent} rule for worn hat: vanilla");
    others.Add(Rule(absent));
    Check(OrderedRuleEngine.Find(others, "hat", inBed, drafted) == -1, $"Empty {absent} rule: vanilla");
    others.Add(Rule(RuleState.Normal, "hat"));
    Check(OrderedRuleEngine.Find(others, "hat", inBed, drafted) == others.Count - 1, $"Default overrides vanilla in {absent}");
}
Check(OrderedRuleEngine.Find(new List<AppearanceRule> { Rule(RuleState.Drafted, "hat") }, "hat", true, true) == -1,
    "Drafted in bed without a bed rule: vanilla");
var general = Rule(RuleState.Normal, "hat");
var specific = Rule(RuleState.Bed, "hat");
Check(OrderedRuleEngine.Find(new List<AppearanceRule> { general, specific }, "hat", true, false) == 0,
    "Higher default overrides a lower bed rule");
Check(OrderedRuleEngine.Find(new List<AppearanceRule> { specific, general }, "hat", true, false) == 0,
    "Higher bed rule overrides a lower default");
Check(OrderedRuleEngine.Find(new List<AppearanceRule> { general }, "hat", true, true) == 0,
    "Default overrides vanilla when drafted in bed too");
var show = Rule(RuleState.Bed, "hat");
var hide = Rule(RuleState.Bed, "hat"); hide.HideHat = hide.HideBeard = hide.HideHair = true;
rules = new List<AppearanceRule> { show, hide };
Check(ReferenceEquals(rules[OrderedRuleEngine.Find(rules, "hat", true, false)], show), "Top show beats lower hide");
rules.Reverse();
Check(ReferenceEquals(rules[OrderedRuleEngine.Find(rules, "hat", true, false)], hide), "Top hide beats lower show");
rules.RemoveAt(0);
Check(ReferenceEquals(rules[OrderedRuleEngine.Find(rules, "hat", true, false)], show), "Deleting winner exposes next rule");
rules[0].Headgear.Clear();
Check(OrderedRuleEngine.Find(rules, "hat", true, false) == -1, "Removing target makes rule inactive");
Check(OrderedRuleEngine.Find(new List<AppearanceRule>(), "hat", true, true) == -1, "No rules = game behavior");
Check(OrderedRuleEngine.Find(null, "hat", false, false) == -1, "Missing list safe");
Check(OrderedRuleEngine.Find(new List<AppearanceRule> { null }, "hat", false, false) == -1, "Missing entry safe");
Check(!Rule((RuleState)99, "hat").Matches(false, false), "Unknown state never matches before normalization");
foreach (RuleState state in Enum.GetValues<RuleState>())
{
    var modes = new[] { (VisibilityMode.ShowBoth, false, false), (VisibilityMode.ShowHair, false, true),
        (VisibilityMode.ShowBeard, true, false), (VisibilityMode.HideBoth, true, true) };
    foreach (var (mode, hair, beard) in modes)
    {
        var migrated = OrderedRuleEngine.ConvertLegacy("modded.hat", state, mode);
        Check(migrated.State == state && migrated.Headgear.Count == 1 && migrated.Headgear[0] == "modded.hat", "Migration preserves state and unknown mod targets");
        Check(migrated.HideHair == hair && migrated.HideBeard == beard && !migrated.HideHat, "Migration preserves original choices without hiding hats");
    }
    Check(OrderedRuleEngine.ConvertLegacy("hat", state, VisibilityMode.Default) == null, "No explicit legacy default rule");
    Check(OrderedRuleEngine.ConvertLegacy("hat", state, (VisibilityMode)999) == null, "Unknown legacy value falls back to game");
}
Console.WriteLine($"{assertions} assertions passed.");
