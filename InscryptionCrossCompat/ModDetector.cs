using BepInEx;
using BepInEx.Bootstrap;
using DiskCardGame;
using InscryptionAPI.Card;
using System.Linq;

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
            return CardManager.AllCardsCopy.Any(card => card != null && card.name == cardName);
        }
    }
}