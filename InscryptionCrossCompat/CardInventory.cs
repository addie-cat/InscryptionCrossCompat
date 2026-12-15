using DiskCardGame;
using InscryptionAPI.Card;
using System.Collections.Generic;
using System.Linq;

namespace InscryptionCrossCompat
{
    internal static class CardInventory
    {
        internal static void LogSummary()
        {
            var cards = CardManager.AllCardsCopy.ToList();
            LogOwnershipSummary(cards);

            Plugin.Log.LogInfo($"Total registered cards: {cards.Count}");
            Plugin.Log.LogInfo($"Base game card count: {CardManager.BaseGameCards.Count}");

            Plugin.Log.LogInfo($"Contains LFTD Goose: {cards.Any(card => card.name == ModIdentifiers.LftdPrefix + "_Goose")}");
            Plugin.Log.LogInfo($"Contains Cactus Cat: {cards.Any(card => card.name == ModIdentifiers.SomeFelinesPrefix + "_Cactus_Cat")}");
            LogCardMetadata(cards, ModIdentifiers.LftdPrefix + "_Goose");
            LogCardMetadata(cards, ModIdentifiers.SomeFelinesPrefix + "_Cactus_Cat");

            LogFullInventory(cards);
        }

        private static void LogCardMetadata(List<CardInfo> cards, string cardName)
        {
            var card = cards.FirstOrDefault(c => c.name == cardName);

            if (card == null)
            {
                Plugin.Log.LogWarning($"Could not find card: {cardName}");
                return;
            }

            string modTag = card.GetModTag() ?? "<none>";
            string modPrefix = card.GetModPrefix() ?? "<none>";

            Plugin.Log.LogInfo(
                $"Card metadata [{card.name}]: modTag='{modTag}', modPrefix='{modPrefix}'");
        }

        private static void LogOwnershipSummary(List<CardInfo> cards)
        {
            var groups = cards
                .GroupBy(card => new
                {
                    ModTag = string.IsNullOrEmpty(card.GetModTag())
                        ? "<none>"
                        : card.GetModTag(),

                    ModPrefix = string.IsNullOrEmpty(card.GetModPrefix())
                        ? "<none>"
                        : card.GetModPrefix()
                })
                .OrderBy(group => group.Key.ModTag)
                .ThenBy(group => group.Key.ModPrefix);

            foreach (var group in groups)
            {
                Plugin.Log.LogInfo(
                    $"Card group: modTag='{group.Key.ModTag}', " +
                    $"modPrefix='{group.Key.ModPrefix}', " +
                    $"count={group.Count()}");
            }
        }

        private static void LogFullInventory(List<CardInfo> cards)
        {
            var sortedCards = cards
                .Where(card => card != null)
                .OrderBy(
                    card => card.DisplayedNameEnglish ?? card.name,
                    System.StringComparer.OrdinalIgnoreCase)
                .ThenBy(
                    card => card.name,
                    System.StringComparer.OrdinalIgnoreCase)
                .ToList();

            Plugin.Log.LogInfo(
                $"CARD_INVENTORY_BEGIN: count={sortedCards.Count}");

            Plugin.Log.LogInfo(string.Join(",", new[]
            {
                "RecordType",
                "DisplayName",
                "InternalName",
                "ModGUID",
                "ModPrefix",
                "Temple",
                "MetaCategories",
                "Tribes",
                "Traits",
                "Attack",
                "Health",
                "HideStats",
                "BloodCost",
                "BonesCost",
                "EnergyCost",
                "GemsCost",
                "Abilities",
                "SpecialAbilities",
                "Description",
                "AppearanceBehaviours",
                "OnePerDeck",
                "Sacrificable",
                "SpecialStatIcon",
                "Gemified",
                "Portrait",
                "PixelPortrait",
                "AlternatePortrait",
                "AnimatedPortrait",
                "TitleGraphic",
                "DefaultEvolutionName",
                "ModCount"
            }));

            foreach (var card in sortedCards)
            {
                var values = new[]
                {
                    "CARD",
                    card.DisplayedNameEnglish,
                    card.name,
                    card.GetModTag(),
                    card.GetModPrefix(),
                    card.temple.ToString(),
                    FormatList(card.metaCategories),
                    FormatTribes(card.tribes),
                    FormatList(card.traits),
                    card.Attack.ToString(),
                    card.Health.ToString(),
                    card.hideAttackAndHealth.ToString(),
                    card.BloodCost.ToString(),
                    card.BonesCost.ToString(),
                    card.EnergyCost.ToString(),
                    FormatList(card.GemsCost),
                    FormatAbilities(card.Abilities),
                    FormatList(card.SpecialAbilities),
                    card.description,
                    FormatList(card.appearanceBehaviour),
                    card.onePerDeck.ToString(),
                    card.Sacrificable.ToString(),
                    card.SpecialStatIcon.ToString(),
                    card.Gemified.ToString(),
                    AssetName(card.portraitTex),
                    AssetName(card.pixelPortrait),
                    AssetName(card.alternatePortrait),
                    AssetName(card.AnimatedPortrait),
                    AssetName(card.titleGraphic),
                    card.defaultEvolutionName,
                    card.Mods.Count.ToString()
                };

                Plugin.Log.LogInfo(string.Join(",", values.Select(CsvEscape)));
            }

            Plugin.Log.LogInfo(
                $"CARD_INVENTORY_END: exported={sortedCards.Count}");
        }

        private static string FormatList<T>(IEnumerable<T> values)
        {
            if (values == null)
                return "<none>";

            var items = values
                .Select(value => value.ToString())
                .ToList();

            return items.Count == 0
                ? "<none>"
                : string.Join("; ", items);
        }

        private static string FormatTribes(IEnumerable<Tribe> tribes)
        {
            if (tribes == null)
                return "<none>";

            var items = tribes
                .Select(tribe => $"{tribe} [{(int)tribe}]")
                .ToList();

            return items.Count == 0
                ? "<none>"
                : string.Join("; ", items);
        }

        private static string FormatAbilities(IEnumerable<Ability> abilities)
        {
            if (abilities == null)
                return "<none>";

            var items = abilities.Select(ability =>
            {
                var info = AbilitiesUtil.GetInfo(ability);
                var displayName = info?.rulebookName ?? "<unregistered>";

                return $"{displayName} [{ability}, {(int)ability}]";
            }).ToList();

            return items.Count == 0
                ? "<none>"
                : string.Join("; ", items);
        }

        private static string AssetName(UnityEngine.Object asset)
        {
            return asset == null
                ? "<none>"
                : asset.name;
        }

        private static string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
                value = "<none>";

            value = value
                .Replace("\\", "\\\\")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t")
                .Replace("\"", "\"\"");

            return $"\"{value}\"";
        }
    }
}