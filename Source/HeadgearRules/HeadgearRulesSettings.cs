using System.Collections.Generic;
using System.Linq;
using Verse;

namespace HeadgearRules
{
    // Kept for loading the original dictionary without changing its serialized type.
    public sealed class HeadgearRule : IExposable
    {
        public VisibilityMode Bed;
        public VisibilityMode Drafted;
        public VisibilityMode Normal;
        public void ExposeData()
        {
            Scribe_Values.Look(ref Bed, "bed", VisibilityMode.Default);
            Scribe_Values.Look(ref Drafted, "drafted", VisibilityMode.Default);
            Scribe_Values.Look(ref Normal, "normal", VisibilityMode.Default);
        }
    }

    public sealed partial class AppearanceRule : IExposable
    {
        public void ExposeData()
        {
            Scribe_Values.Look(ref State, "state", RuleState.Normal);
            Scribe_Values.Look(ref HideHair, "hideHair", false);
            Scribe_Values.Look(ref HideBeard, "hideBeard", false);
            Scribe_Values.Look(ref HideHat, "hideHat", false);
            Scribe_Collections.Look(ref Headgear, "headgear", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                Headgear = (Headgear ?? new List<string>()).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
                if (State < RuleState.Bed || State > RuleState.Normal) State = RuleState.Normal;
            }
        }
    }

    public sealed class HeadgearRulesSettings : ModSettings
    {
        public bool EnableDetailedLogging;
        public Dictionary<string, HeadgearRule> Rules = new();
        public List<AppearanceRule> OrderedRules = new();
        private int formatVersion = 1;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref EnableDetailedLogging, "enableDetailedLogging", false);
            Scribe_Values.Look(ref formatVersion, "formatVersion", 0);
            Scribe_Collections.Look(ref Rules, "rules", LookMode.Value, LookMode.Deep);
            Scribe_Collections.Look(ref OrderedRules, "orderedRules", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                OrderedRules ??= new List<AppearanceRule>();
                Rules ??= new Dictionary<string, HeadgearRule>();
                if (formatVersion == 0 && OrderedRules.Count == 0)
                {
                    foreach (RuleState state in new[] { RuleState.Bed, RuleState.Drafted, RuleState.Normal })
                    {
                        foreach (var entry in Rules.OrderBy(x => x.Key, System.StringComparer.Ordinal))
                        {
                            if (entry.Value == null) continue;
                            AddLegacy(entry.Key, state, state == RuleState.Bed ? entry.Value.Bed :
                                state == RuleState.Drafted ? entry.Value.Drafted : entry.Value.Normal);
                        }
                    }
                }
                OrderedRules.RemoveAll(x => x == null);
                Rules.Clear();
                formatVersion = 1;
            }
            base.ExposeData();
        }

        private void AddLegacy(string defName, RuleState state, VisibilityMode mode)
        {
            var rule = OrderedRuleEngine.ConvertLegacy(defName, state, mode);
            if (rule == null) return;
            var group = OrderedRules.FirstOrDefault(x => x.State == rule.State && x.HideHair == rule.HideHair && x.HideBeard == rule.HideBeard && !x.HideHat);
            if (group == null) OrderedRules.Add(rule);
            else if (!group.Headgear.Contains(defName)) group.Headgear.Add(defName);
        }
    }
}
