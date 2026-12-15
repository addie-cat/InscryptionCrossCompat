using System;

namespace InscryptionCrossCompat
{
    internal static class CompatibilityManager
    {
        internal static void Initialize()
        {
            DetectMods();

            TribeInventory.ConfigureCanonicalTribes();

            //CardInventory.LogSummary();
            //TribeInventory.LogSummary();
            //AbilityInventory.LogSummary();
            //AbilityInventory.LogUsageMatrix();
        }

        private static void DetectMods()
        {
            bool sigilarium = ModDetector.IsLoaded(ModIdentifiers.SigilariumGuid);
            bool bestiary = ModDetector.IsLoaded(ModIdentifiers.BestiaryGuid);
            bool bundleOfTotems = ModDetector.IsLoaded(ModIdentifiers.BundleOfTotemsGuid);
            bool jsonLoader = ModDetector.IsLoaded(ModIdentifiers.JsonLoaderGuid);
            // Use these as flag cards for JSONLoader mods to tell if they exist
            bool lftd = ModDetector.IsCardLoaded(ModIdentifiers.LftdPrefix + "_Goose");
            bool someFelines = ModDetector.IsCardLoaded(ModIdentifiers.SomeFelinesPrefix + "_Cactus_Cat");


            Plugin.Log.LogInfo($"Bundle of Totems detected: {bundleOfTotems}");
            Plugin.Log.LogInfo($"Sigilarium detected: {sigilarium}");
            Plugin.Log.LogInfo($"Bestiary detected: {bestiary}");
            Plugin.Log.LogInfo($"JSONLoader detected: {jsonLoader}");
            Plugin.Log.LogInfo($"LFTD detected: {lftd}");
            Plugin.Log.LogInfo($"Some Felines detected: {someFelines}");

        }
    }
}