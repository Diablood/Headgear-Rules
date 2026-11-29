using System;
using System.Collections.Generic;

namespace HeadgearRules
{
    public enum RuleState { Bed = 0, Drafted = 1, Normal = 2 }

    public sealed partial class AppearanceRule
    {
        public RuleState State = RuleState.Normal;
        public bool HideHair;
        public bool HideBeard;
        public bool HideHat;
        public List<string> Headgear = new();

        public bool Matches(bool inBed, bool drafted) =>
            State == RuleState.Normal || State == (inBed ? RuleState.Bed : drafted ? RuleState.Drafted : RuleState.Normal);
    }

    internal static class OrderedRuleEngine
    {
        internal static int Find(IReadOnlyList<AppearanceRule> rules, string defName, bool inBed, bool drafted)
        {
            if (rules == null || defName == null) return -1;
            for (int i = 0; i < rules.Count; i++)
            {
                var rule = rules[i];
                if (rule != null && rule.Matches(inBed, drafted) && rule.Headgear?.Contains(defName) == true)
                    return i;
            }
            return -1;
        }

        internal static AppearanceRule ConvertLegacy(string defName, RuleState state, VisibilityMode mode)
        {
            mode = VisibilityRules.Normalize(mode);
            if (mode == VisibilityMode.Default) return null;
            return new AppearanceRule
            {
                State = state,
                HideHair = mode == VisibilityMode.ShowBeard || mode == VisibilityMode.HideBoth,
                HideBeard = mode == VisibilityMode.ShowHair || mode == VisibilityMode.HideBoth,
                HideHat = false,
                Headgear = new List<string> { defName }
            };
        }
    }
}
