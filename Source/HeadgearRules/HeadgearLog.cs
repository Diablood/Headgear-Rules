using UnityEngine;
using Verse;

namespace HeadgearRules
{
    /// <summary>
    /// Centralized logging for the mod.
    ///
    /// Informational messages only go to Player.log when developer mode or the
    /// mod's detailed logging option is enabled. Warnings and errors are always
    /// visible through Verse.Log.
    /// </summary>
    public static class HeadgearLog
    {
        public static bool DetailedLoggingEnabled =>
            Prefs.DevMode || (HeadgearRulesMod.Settings?.EnableDetailedLogging ?? false);

        public static void Message(string message)
        {
            if (!DetailedLoggingEnabled)
            {
                return;
            }

            Debug.Log(ModConstants.LogPrefix + " " + message);
        }

        public static void Warning(string message)
        {
            Log.Warning(ModConstants.LogPrefix + " " + message);
        }

        public static void Error(string message)
        {
            Log.Error(ModConstants.LogPrefix + " " + message);
        }

        public static void WarningOnce(string message, int key)
        {
            Log.WarningOnce(ModConstants.LogPrefix + " " + message, key);
        }

        public static void ErrorOnce(string message, int key)
        {
            Log.ErrorOnce(ModConstants.LogPrefix + " " + message, key);
        }
    }
}
