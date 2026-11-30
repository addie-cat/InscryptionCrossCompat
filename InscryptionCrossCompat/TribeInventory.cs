using DiskCardGame;
using InscryptionAPI.Card;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InscryptionCrossCompat
{
    internal static class TribeInventory
    {
        internal static void LogSummary()
        {
            var tribes = TribeManager.NewTribes;

            Plugin.Log.LogInfo($"Total registered custom tribes: {tribes.Count}");

            foreach (var tribe in tribes)
            {
                Plugin.Log.LogInfo(
                    $"Tribe: guid='{tribe.guid}', " +
                    $"name='{tribe.name}', " +
                    $"enum='{tribe.tribe}', " +
                    $"tribeChoice={tribe.tribeChoice}");
            }

            var cards = CardManager.AllCardsCopy.ToList();

            foreach (var tribe in tribes)
            {
                int cardCount = cards.Count(card => card.IsOfTribe(tribe.tribe));

                Plugin.Log.LogInfo(
                    $"Tribe card count: guid='{tribe.guid}', " +
                    $"name='{tribe.name}', count={cardCount}");
            }

            foreach (var tribe in tribes.Where(t =>
                t.name.Equals("Rodent", StringComparison.OrdinalIgnoreCase)))
            {
                var members = cards
                    .Where(card => card.IsOfTribe(tribe.tribe))
                    .OrderBy(card => card.name);

                foreach (var card in members)
                {
                    Plugin.Log.LogInfo(
                        $"Rodent member [{tribe.guid}/{tribe.name}]: " +
                        $"{card.name}, " +
                        $"modTag='{card.GetModTag() ?? "<none>"}', " +
                        $"modPrefix='{card.GetModPrefix() ?? "<none>"}'");
                }
            }
        }
        internal static void RegisterCardListModifier()
        {
            CardManager.ModifyCardList += MigrateRodentTribe;
        }

        private static List<CardInfo> MigrateRodentTribe(List<CardInfo> cards)
        {
            var migratedCards = new List<string>();

            var sigilariumRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == "nevernamed.inscryption.sigils"
                  && t.name == "Rodent");

            var botRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == "Lily.BOT"
                  && t.name == "rodent");

            int oldBefore = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(sigilariumRodent.tribe));

            int botBefore = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(botRodent.tribe));

            if (sigilariumRodent == null || botRodent == null)
                return cards;

            int migrated = 0;

            foreach (var card in cards)
            {
                if (card.tribes == null ||
                    !card.tribes.Contains(sigilariumRodent.tribe))
                    continue;

                // Detach the tribe list from the original card definition.
                card.tribes = new List<Tribe>(card.tribes);

                // Migrate the tribe membership.
                // we are doing the removal manually because the API's RemoveTribes implementation is busted
                card.tribes.RemoveAll(t => t == sigilariumRodent.tribe);
                card.AddTribes(botRodent.tribe);
                migratedCards.Add(card.name);

                migrated++;
            }

            if (migrated > 0)
            {
                Plugin.Log.LogInfo(
                    $"Migrated {migratedCards.Count} cards from Sigilarium Rodent " +
                    $"to Bundle of Totems Rodent: {string.Join(", ", migratedCards)}");
            }

            int oldAfter = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(sigilariumRodent.tribe));

            int botAfter = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(botRodent.tribe));

            Plugin.Log.LogInfo(
                $"Rodent migration pass: old={oldBefore}->{oldAfter}, " +
                $"BOT={botBefore}->{botAfter}, migrated={migrated}");

            return cards;
        }

        internal static void ConfigureCanonicalTribes()
        {
            var botRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == "Lily.BOT" && t.name == "rodent");

            var sigilariumRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == "nevernamed.inscryption.sigils" &&
                     t.name == "Rodent");

            // Only disable the legacy tribe if its replacement exists.
            if (botRodent == null || sigilariumRodent == null)
                return;

            if (sigilariumRodent.tribeChoice)
            {
                sigilariumRodent.tribeChoice = false;

                Plugin.Log.LogInfo("Disabled tribe-choice eligibility for Sigilarium Rodent.");
            }
        }
    }
}