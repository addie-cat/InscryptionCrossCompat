
using DiskCardGame;
using InscryptionAPI.Card;
using System.Collections.Generic;

namespace InscryptionCrossCompat
{
    internal static class CardListModifier
    {
        internal static void Register()
        {
            // Ensure our modifier runs after other registered modifiers.
            CardManager.ModifyCardList -= Apply;
            CardManager.ModifyCardList += Apply;

            Plugin.Log.LogInfo("Registered Cross-Compat card-list modifier.");
        }

        private static List<CardInfo> Apply(List<CardInfo> cards)
        {
            // Existing tribe migration.
            cards = TribeInventory.MigrateRodentTribe(cards);

            // Apply card consolidations.
            cards = CardResolutions.Apply(cards);

            TribeInventory.ApplyFelineTribeChanges(cards);
            TribeInventory.ApplyCrustaceanTribeChanges(cards);
            TribeInventory.ApplyAquaticTribeChanges(cards);
            TribeInventory.ApplyUndeadTribeChanges(cards);
            TribeInventory.ApplySquirrelTribeChanges(cards);

            return cards;
        }
    }
}
