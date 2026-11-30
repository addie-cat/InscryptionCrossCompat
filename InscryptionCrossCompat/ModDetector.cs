using BepInEx;
using BepInEx.Bootstrap;
using DiskCardGame;

namespace InscryptionCrossCompat
{
    internal static class ModDetector
    {
        internal static bool IsLoaded(string pluginGuid)
        {
            return Chainloader.PluginInfos.ContainsKey(pluginGuid);
        }

        internal static bool IsCardLoaded(string cardName)
        {
            return CardLoader.GetCardByName(cardName) != null;
        }
    }
}