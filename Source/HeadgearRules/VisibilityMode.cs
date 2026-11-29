namespace HeadgearRules
{
    // Original serialized values retained solely for migration.
    public enum VisibilityMode { Default = 0, ShowBoth = 1, ShowHair = 2, ShowBeard = 3, HideBoth = 4 }
    internal static class VisibilityRules
    {
        internal static VisibilityMode Normalize(VisibilityMode mode) =>
            mode >= VisibilityMode.Default && mode <= VisibilityMode.HideBoth ? mode : VisibilityMode.Default;
    }
}
