using System;

namespace InscryptionCrossCompat
{
    internal static class CompatibilityManager
    {
        internal static void Initialize()
        {
            DetectMods();

            TribeInventory.ConfigureCanonicalTribes();

            CardInventory.LogSummary();
            TribeInventory.LogSummary();
            AbilityInventory.LogUsageMatrix();
        }

        private static void DetectMods()
        {
            bool sigilarium = ModDetector.IsLoaded("nevernamed.inscryption.sigils");
            bool bestiary = ModDetector.IsLoaded("nevernamedscustominscryptioncards");
            bool bundleOfTotems = ModDetector.IsLoaded("Lily.BOT");
            bool jsonLoader = ModDetector.IsLoaded("MADH.inscryption.JSONLoader");
            // Use these as flag cards for JSONLoader mods to tell if they exist
            bool lftd = ModDetector.IsCardLoaded("LFTD_Goose");
            bool someFelines = ModDetector.IsCardLoaded("liirectsFE_Cactus_Cat");


            Plugin.Log.LogInfo($"Bundle of Totems detected: {bundleOfTotems}");
            Plugin.Log.LogInfo($"Sigilarium detected: {sigilarium}");
            Plugin.Log.LogInfo($"Bestiary detected: {bestiary}");
            Plugin.Log.LogInfo($"JSONLoader detected: {jsonLoader}");
            Plugin.Log.LogInfo($"LFTD detected: {lftd}");
            Plugin.Log.LogInfo($"Some Felines detected: {someFelines}");

        }
    }
}