using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace HeadgearRules
{
    public sealed class HeadgearRulesMod : Mod
    {
        internal static HeadgearRulesSettings Settings { get; private set; }
        internal static int SettingsRevision { get; private set; }
        private Vector2 ruleScroll, hatScroll;
        private string search = "";
        private int selected = -1;
        private List<ThingDef> headgear;
        private const float RuleHeight = 82f;

        public HeadgearRulesMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<HeadgearRulesSettings>();
            new Harmony("diablood.headgearrules").PatchAll(typeof(HeadgearRulesMod).Assembly);
            HeadgearLog.Message("Ordered render rules initialized.");
        }

        public override string SettingsCategory() => "HR_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            headgear ??= DefDatabase<ThingDef>.AllDefsListForReading.Where(HeadgearCatalog.Includes)
                .OrderBy(d => d.label).ThenBy(d => d.defName).ToList();
            if (selected >= Settings.OrderedRules.Count) selected = Settings.OrderedRules.Count - 1;
            if (selected < 0 && Settings.OrderedRules.Count > 0) selected = 0;
            Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 52f), "HR_Description".Translate());
            float leftWidth = (inRect.width - 18f) * 0.48f;
            float contentTop = inRect.y + 56f;
            var left = new Rect(inRect.x, contentTop, leftWidth, Math.Max(0f, inRect.height - 92f));
            var right = new Rect(left.xMax + 18f, contentTop, inRect.width - leftWidth - 18f, left.height);
            DrawRules(left);
            DrawHats(right);
            Widgets.CheckboxLabeled(new Rect(inRect.x, inRect.yMax - 28f, inRect.width, 24f),
                "HR_EnableVerboseLogging".Translate(), ref Settings.EnableDetailedLogging);
        }

        private void DrawRules(Rect rect)
        {
            Widgets.Label(new Rect(rect.x, rect.y, rect.width, 28f), "HR_Rules".Translate());
            if (Widgets.ButtonText(new Rect(rect.x, rect.y + 32f, rect.width, 28f), "HR_AddRule".Translate()))
            {
                Settings.OrderedRules.Add(new AppearanceRule());
                selected = Settings.OrderedRules.Count - 1;
                ruleScroll.y = Math.Max(0f, Settings.OrderedRules.Count * RuleHeight - (rect.height - 68f));
                WriteSettings();
            }
            var outer = new Rect(rect.x, rect.y + 68f, rect.width, Math.Max(0f, rect.height - 68f));
            float viewHeight = Math.Max(70f, Settings.OrderedRules.Count * RuleHeight);
            bool needsScroll = viewHeight > outer.height;
            if (!needsScroll) ruleScroll = Vector2.zero;
            var view = new Rect(0f, 0f, rect.width - (needsScroll ? 18f : 0f), viewHeight);
            Widgets.BeginScrollView(outer, ref ruleScroll, view, showScrollbars: needsScroll);
            int moveFrom = -1, moveTo = -1, remove = -1;
            for (int i = 0; i < Settings.OrderedRules.Count; i++)
            {
                var rule = Settings.OrderedRules[i];
                float y = i * RuleHeight;
                var card = new Rect(0f, y, view.width, RuleHeight - 6f);
                Widgets.DrawBoxSolid(card, i == selected ? new Color(0.20f, 0.27f, 0.33f, 0.85f) : new Color(0.14f, 0.14f, 0.14f, 0.7f));
                bool wasEnabled = GUI.enabled;
                GUI.enabled = wasEnabled && i > 0;
                if (Widgets.ButtonText(new Rect(view.width - 99f, y + 6f, 28f, 28f), "↑")) { moveFrom = i; moveTo = i - 1; }
                GUI.enabled = wasEnabled && i < Settings.OrderedRules.Count - 1;
                if (Widgets.ButtonText(new Rect(view.width - 68f, y + 6f, 28f, 28f), "↓")) { moveFrom = i; moveTo = i + 1; }
                GUI.enabled = wasEnabled;
                if (Widgets.ButtonText(new Rect(view.width - 37f, y + 6f, 28f, 28f), "×")) remove = i;
                TooltipHandler.TipRegion(new Rect(view.width - 99f, y + 6f, 90f, 28f), "HR_OrderHelp".Translate());
                var stateRect = new Rect(6f, y + 6f, view.width - 110f, 28f);
                if (rule.State == RuleState.Normal) TooltipHandler.TipRegion(stateRect, "HR_DefaultHelp".Translate());
                if (Widgets.ButtonText(stateRect, ("HR_State_" + rule.State).Translate()))
                {
                    selected = i;
                    var options = new List<FloatMenuOption>();
                    foreach (RuleState state in Enum.GetValues<RuleState>())
                    {
                        var chosen = state;
                        options.Add(new FloatMenuOption(("HR_State_" + state).Translate(), () => { rule.State = chosen; WriteSettings(); }));
                    }
                    Find.WindowStack.Add(new FloatMenu(options));
                }
                bool hair = rule.HideHair, beard = rule.HideBeard, hat = rule.HideHat;
                float toggleWidth = (view.width - 16f) / 3f;
                var hairRect = new Rect(6f, y + 44f, toggleWidth - 4f, 24f);
                var beardRect = new Rect(6f + toggleWidth, y + 44f, toggleWidth - 4f, 24f);
                var hatRect = new Rect(6f + toggleWidth * 2f, y + 44f, toggleWidth - 4f, 24f);
                DrawLeadingCheckbox(hairRect, "HR_Hair".Translate(), ref rule.HideHair);
                DrawLeadingCheckbox(beardRect, "HR_Beard".Translate(), ref rule.HideBeard);
                DrawLeadingCheckbox(hatRect, "HR_Hat".Translate(), ref rule.HideHat);
                TooltipHandler.TipRegion(hairRect, "HR_HideHair".Translate());
                TooltipHandler.TipRegion(beardRect, "HR_HideBeard".Translate());
                TooltipHandler.TipRegion(hatRect, "HR_HideHat".Translate());
                if (hair != rule.HideHair || beard != rule.HideBeard || hat != rule.HideHat)
                {
                    selected = i;
                    WriteSettings();
                }
            }
            if (Settings.OrderedRules.Count == 0) Widgets.Label(new Rect(0, 0, view.width, 70f), "HR_NoRules".Translate());
            Widgets.EndScrollView();
            if (remove >= 0)
            {
                Settings.OrderedRules.RemoveAt(remove);
                if (selected > remove) selected--;
                else if (selected == remove) selected = Math.Min(remove, Settings.OrderedRules.Count - 1);
                WriteSettings();
            }
            else if (moveFrom >= 0)
            {
                var rule = Settings.OrderedRules[moveFrom];
                Settings.OrderedRules.RemoveAt(moveFrom);
                Settings.OrderedRules.Insert(moveTo, rule);
                if (selected == moveFrom) selected = moveTo;
                else if (selected == moveTo) selected = moveFrom;
                WriteSettings();
            }
        }

        private static void DrawLeadingCheckbox(Rect rect, string label, ref bool value)
        {
            Widgets.ToggleInvisibleDraggable(rect, ref value, doMouseoverSound: true);
            Widgets.CheckboxDraw(rect.x, rect.y + (rect.height - 24f) / 2f, value, false, 24f);
            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(rect.x + 28f, rect.y, rect.width - 28f, rect.height), label);
            Text.Anchor = previousAnchor;
        }

        private void DrawHats(Rect rect)
        {
            Widgets.Label(new Rect(rect.x, rect.y, rect.width, 28f), "HR_Hats".Translate());
            if (selected < 0 || selected >= Settings.OrderedRules.Count)
            {
                Widgets.Label(new Rect(rect.x, rect.y + 36f, rect.width, 80f), "HR_SelectRule".Translate());
                return;
            }
            var rule = Settings.OrderedRules[selected];
            var statusRect = new Rect(rect.x, rect.y + 30f, rect.width, 28f);
            if (rule.Headgear.Count == 0)
            {
                Color previousColor = GUI.color;
                GUI.color = Color.yellow;
                Widgets.Label(statusRect, "HR_NoHatsSelected".Translate());
                GUI.color = previousColor;
                TooltipHandler.TipRegion(statusRect, "HR_NoHatsSelectedHelp".Translate());
            }
            else Widgets.Label(statusRect, ("HR_State_" + rule.State).Translate());
            string next = Widgets.TextField(new Rect(rect.x, rect.y + 64f, rect.width, 28f), search);
            TooltipHandler.TipRegion(new Rect(rect.x, rect.y + 64f, rect.width, 28f), "HR_Search".Translate());
            if (next != search) { search = next; hatScroll = Vector2.zero; }
            var filtered = headgear.Where(d => search.Length == 0 || (d.label ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.defName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            float half = (rect.width - 6f) / 2f;
            if (Widgets.ButtonText(new Rect(rect.x, rect.y + 98f, half, 28f), "HR_SelectFiltered".Translate()))
            {
                foreach (var def in filtered) if (!rule.Headgear.Contains(def.defName)) rule.Headgear.Add(def.defName);
                WriteSettings();
            }
            if (Widgets.ButtonText(new Rect(rect.x + half + 6f, rect.y + 98f, half, 28f), "HR_ClearFiltered".Translate()))
            {
                foreach (var def in filtered) rule.Headgear.Remove(def.defName);
                WriteSettings();
            }
            var outer = new Rect(rect.x, rect.y + 136f, rect.width, Math.Max(0f, rect.height - 136f));
            var view = new Rect(0, 0, rect.width - 18f, filtered.Count * 36f);
            Widgets.BeginScrollView(outer, ref hatScroll, view);
            int first = Math.Max(0, (int)(hatScroll.y / 36f) - 1);
            int last = Math.Min(filtered.Count, first + (int)(outer.height / 36f) + 3);
            for (int i = first; i < last; i++)
            {
                var def = filtered[i];
                bool chosen = rule.Headgear.Contains(def.defName), previous = chosen;
                Widgets.ThingIcon(new Rect(0, i * 36f, 30f, 30f), def);
                var row = new Rect(36f, i * 36f, view.width - 36f, 30f);
                Widgets.CheckboxLabeled(row, def.LabelCap, ref chosen);
                TooltipHandler.TipRegion(row, def.LabelCap + "\n" + def.defName + "\n" + (def.modContentPack?.Name ?? ""));
                if (previous != chosen)
                {
                    if (chosen) rule.Headgear.Add(def.defName); else rule.Headgear.Remove(def.defName);
                    WriteSettings();
                }
            }
            Widgets.EndScrollView();
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            SettingsRevision++;
            PortraitsCache.Clear();
            if (Current.Game != null)
                foreach (var map in Find.Maps)
                    foreach (var pawn in map.mapPawns.AllPawnsSpawned)
                    {
                        if (pawn.Drawer?.renderer?.renderTree?.rootNode != null) pawn.Drawer.renderer.renderTree.rootNode.requestRecache = true;
                        GlobalTextureAtlasManager.TryMarkPawnFrameSetDirty(pawn);
                    }
        }
    }
}
