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

        internal static List<CardInfo> MigrateRodentTribe(List<CardInfo> cards)
        {
            var migratedCards = new List<string>();

            var sigilariumRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.SigilariumGuid
                  && t.name == "Rodent");

            var botRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid
                  && t.name == "rodent");

            if (sigilariumRodent == null || botRodent == null)
                return cards;

            int oldBefore = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(sigilariumRodent.tribe));

            int botBefore = cards.Count(card =>
                card.tribes != null &&
                card.tribes.Contains(botRodent.tribe));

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
            }

            if (migratedCards.Count() > 0)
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
                $"BOT={botBefore}->{botAfter}, migrated={migratedCards.Count}");

            return cards;
        }

        internal static void ConfigureCanonicalTribes()
        {
            var botRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid && t.name == "rodent");

            var sigilariumRodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.SigilariumGuid &&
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


        internal static void ApplyFelineTribeChanges(List<CardInfo> cards)
        {
            if (cards == null)
                return;

            var feline = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid &&
                     string.Equals(t.name, "feline", StringComparison.OrdinalIgnoreCase));

            if (feline == null)
            {
                Plugin.Log.LogWarning("Bundle of Totems Feline tribe unavailable. Skipping Feline additions.");
                return;
            }

            string[] targetNames =
            {
                ModIdentifiers.BestiaryPrefix + " BeastOfExmoor",
                ModIdentifiers.BestiaryPrefix + " Bobcat",
                ModIdentifiers.BestiaryPrefix + " Caracal",
                ModIdentifiers.BestiaryPrefix + " Copycat",
                ModIdentifiers.BestiaryPrefix + " CowardlyLion",
                ModIdentifiers.BestiaryPrefix + " CurlyLeggedCat",
                ModIdentifiers.BestiaryPrefix + " FishingCat",
                ModIdentifiers.BestiaryPrefix + " FishingCatSubmerged",
                ModIdentifiers.BestiaryPrefix + " Sphinx",
                ModIdentifiers.BestiaryPrefix + " SphinxCub"
            };

            int matchedCards = 0;
            int addedCards = 0;
            int missingCards = 0;

            ApplyTribeToTargets(
                cards,
                feline.tribe,
                "Feline",
                ModIdentifiers.BestiaryGuid,
                ModIdentifiers.BestiaryPrefix,
                targetNames,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            // If Some Feline's Fishing Cat exists, remove Feline from LFTD's Fisher Cat (which is not a cat will have be renamed to Fisher)
            if (ModDetector.IsCardLoaded(ModIdentifiers.SomeFelinesPrefix + "_FishingCat"))
            {
                RemoveTribeFromTarget(
                    cards,
                    ModIdentifiers.LftdPrefix + "_FisherCat",
                    ModIdentifiers.JsonLoaderGuid,
                    ModIdentifiers.LftdPrefix,
                    feline.tribe,
                    "Feline");
            }


            Plugin.Log.LogInfo($"Feline tribe pass: matched={matchedCards}, added={addedCards}, missing={missingCards}.");
        }

        internal static void ApplyCrustaceanTribeChanges(List<CardInfo> cards)
        {
            if (cards == null)
                return;

            var crustacean = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.SigilariumGuid &&
                     string.Equals(t.name, "Crustacean", StringComparison.OrdinalIgnoreCase));

            if (crustacean == null)
            {
                Plugin.Log.LogWarning("Sigilarium Crustacean tribe unavailable. Skipping Crustacean additions.");
                return;
            }

            string[] bestiaryTargets =
            {
                ModIdentifiers.BestiaryPrefix + " FrogCrab",
                ModIdentifiers.BestiaryPrefix + " Isopod",
                ModIdentifiers.BestiaryPrefix + " TitanicIsopod"
            };

            string[] lftdTargets =
            {
                ModIdentifiers.LftdPrefix + "_Crab",
                ModIdentifiers.LftdPrefix + "_GiantLobster",
                ModIdentifiers.LftdPrefix + "_Isopod"
            };

            string[] reScrybedTargets =
            {
                ModIdentifiers.ReScrybedPrefix + "_FiddlerCrab"
            };

            int matchedCards = 0;
            int addedCards = 0;
            int missingCards = 0;

            ApplyTribeToTargets(
                cards,
                crustacean.tribe,
                "Crustacean",
                ModIdentifiers.BestiaryGuid,
                ModIdentifiers.BestiaryPrefix,
                bestiaryTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                crustacean.tribe,
                "Crustacean",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.LftdPrefix,
                lftdTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                crustacean.tribe,
                "Crustacean",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.ReScrybedPrefix,
                reScrybedTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            // Isopods arent insects.
            RemoveTribeFromTarget(
                cards,
                ModIdentifiers.LftdPrefix + "_Isopod",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.LftdPrefix,
                Tribe.Insect,
                "Insect");

            // Mussels arent crustaceans.
            RemoveTribeFromTarget(
                cards,
                "re_Mussel",
                "extraVoid.inscryption.RegionExpansions",
                "re",
                crustacean.tribe,
                "Crustacean");

            Plugin.Log.LogInfo($"Crustacean tribe pass: matched={matchedCards}, added={addedCards}, missing={missingCards}.");
        }

        internal static void ApplyAquaticTribeChanges(List<CardInfo> cards)
        {
            if (cards == null)
                return;

            var aquatic = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid &&
                     string.Equals(t.name, "aquatic", StringComparison.OrdinalIgnoreCase));

            if (aquatic == null)
            {
                Plugin.Log.LogWarning("Bundle of Totems Aquatic tribe unavailable. Skipping Aquatic additions.");
                return;
            }

            string[] bestiaryTargets =
            {
                ModIdentifiers.BestiaryPrefix + " AlligatorGar",
                ModIdentifiers.BestiaryPrefix + " Anemone",
                ModIdentifiers.BestiaryPrefix + " AngelShark",
                ModIdentifiers.BestiaryPrefix + " Archerfish",
                ModIdentifiers.BestiaryPrefix + " Bakunawa",
                ModIdentifiers.BestiaryPrefix + " Barnacle",
                ModIdentifiers.BestiaryPrefix + " BeachedWhale",
                ModIdentifiers.BestiaryPrefix + " BlueWhale",
                ModIdentifiers.BestiaryPrefix + " BlueRinged",
                ModIdentifiers.BestiaryPrefix + " Bluebottle",
                ModIdentifiers.BestiaryPrefix + " BobbitWorm",
                ModIdentifiers.BestiaryPrefix + " BoxJelly",
                ModIdentifiers.BestiaryPrefix + " BrineShrimp",
                ModIdentifiers.BestiaryPrefix + " Candiru",
                ModIdentifiers.BestiaryPrefix + " Charybdis",
                ModIdentifiers.BestiaryPrefix + " Cockle",
                ModIdentifiers.BestiaryPrefix + " Coinchenn",
                ModIdentifiers.BestiaryPrefix + " ColossalSquid",
                ModIdentifiers.BestiaryPrefix + " ConeSnail",
                ModIdentifiers.BestiaryPrefix + " Copepod",
                ModIdentifiers.BestiaryPrefix + " Coral",
                ModIdentifiers.BestiaryPrefix + " CrayfishBi",
                ModIdentifiers.BestiaryPrefix + " CrayfishDuo",
                ModIdentifiers.BestiaryPrefix + " Deepstaria",
                ModIdentifiers.BestiaryPrefix + " Dolphin",
                ModIdentifiers.BestiaryPrefix + " Fangtooth",
                ModIdentifiers.BestiaryPrefix + " FireflySquid",
                ModIdentifiers.BestiaryPrefix + " FlyingFish",
                ModIdentifiers.BestiaryPrefix + " Glochidium",
                ModIdentifiers.BestiaryPrefix + " Hafgufa",
                ModIdentifiers.BestiaryPrefix + " HafgufaAlt",
                ModIdentifiers.BestiaryPrefix + " Hagfish",
                ModIdentifiers.BestiaryPrefix + " Hallucigenia",
                ModIdentifiers.BestiaryPrefix + " HallucigeniaFlipped",
                ModIdentifiers.BestiaryPrefix + " Hippopotamus",
                ModIdentifiers.BestiaryPrefix + " Hogfish",
                ModIdentifiers.BestiaryPrefix + " Leatherback",
                ModIdentifiers.BestiaryPrefix + " Livyatan",
                ModIdentifiers.BestiaryPrefix + " LittleBlue",
                ModIdentifiers.BestiaryPrefix + " LittleTurtle",
                ModIdentifiers.BestiaryPrefix + " MantaRay",
                ModIdentifiers.BestiaryPrefix + " MauiDolphin",
                ModIdentifiers.BestiaryPrefix + " MauiDolphinSubmerged",
                ModIdentifiers.BestiaryPrefix + " Minnow",
                ModIdentifiers.BestiaryPrefix + " MoonJelly",
                ModIdentifiers.BestiaryPrefix + " Moray",
                ModIdentifiers.BestiaryPrefix + " Octopus",
                ModIdentifiers.BestiaryPrefix + " ParrotFish",
                ModIdentifiers.BestiaryPrefix + " Prawn",
                ModIdentifiers.BestiaryPrefix + " Pufferfish",
                ModIdentifiers.BestiaryPrefix + " SeaNettle",
                ModIdentifiers.BestiaryPrefix + " Shrimp",
                ModIdentifiers.BestiaryPrefix + " Squidge",
                ModIdentifiers.BestiaryPrefix + " Stonefish",
                ModIdentifiers.BestiaryPrefix + " StrangeTurtle",
                ModIdentifiers.BestiaryPrefix + " TeWheke",
                ModIdentifiers.BestiaryPrefix + " TerribilePescecane",
                ModIdentifiers.BestiaryPrefix + " TitanicIsopod",
                ModIdentifiers.BestiaryPrefix + " Trapezia",
                ModIdentifiers.BestiaryPrefix + " Urchin",
                ModIdentifiers.BestiaryPrefix + " VampireSquid",
                ModIdentifiers.BestiaryPrefix + " WhiteWhale",
                ModIdentifiers.BestiaryPrefix + " YetiCrab",
                ModIdentifiers.BestiaryPrefix + " GreatClawLeft",
                ModIdentifiers.BestiaryPrefix + " GreatClawRight",
                ModIdentifiers.BestiaryPrefix + " FrogCrab",
                ModIdentifiers.BestiaryPrefix + " WorldTurtle",
                ModIdentifiers.BestiaryPrefix + " WorldTurtle2",
                ModIdentifiers.BestiaryPrefix + " WorldTurtle3",
                ModIdentifiers.BestiaryPrefix + " Isopod",
                ModIdentifiers.BestiaryPrefix + " MoreFish",
                ModIdentifiers.BestiaryPrefix + " BadFish",
                ModIdentifiers.BestiaryPrefix + " GoodFish",
                ModIdentifiers.BestiaryPrefix + " Vodyanoy"
            };

            string[] sigilariumTargets =
            {
                ModIdentifiers.SigilariumPrefix + " MoreFish",
                ModIdentifiers.SigilariumPrefix + " BadFish",
                ModIdentifiers.SigilariumPrefix + " GoodFish"
            };

            string[] deadTargets =
            {
                "DeadNevernamed Nokken",
                "DeadNevernamed Vodyanitsa"
            };

            string[] lftdTargets =
            {
                ModIdentifiers.LftdPrefix + "_Alligator",
                ModIdentifiers.LftdPrefix + "_Crab",
                ModIdentifiers.LftdPrefix + "_ElectricEel",
                ModIdentifiers.LftdPrefix + "_Nessie",
                ModIdentifiers.LftdPrefix + "_Penguin",
                ModIdentifiers.LftdPrefix + "_Ahuizotl",
                ModIdentifiers.LftdPrefix + "_Dobhar_chu",
                ModIdentifiers.LftdPrefix + "_GiantLobster"
            };

            string[] vanillaTargets =
            {
                "Otter",
                "MudTurtle",
                "Snapper",
                "Angler_Fish_More",
                "Angler_Fish_Bad",
                "Angler_Fish_Good"
            };

            string[] reScrybedTargets =
            {
                ModIdentifiers.ReScrybedPrefix + "_FiddlerCrab"
            };

            int matchedCards = 0;
            int addedCards = 0;
            int missingCards = 0;

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                ModIdentifiers.BestiaryGuid,
                ModIdentifiers.BestiaryPrefix,
                bestiaryTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                ModIdentifiers.BestiaryGuid,
                "DeadNevernamed",
                deadTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.LftdPrefix,
                lftdTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                null,
                null,
                vanillaTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                ModIdentifiers.SigilariumGuid,
                ModIdentifiers.SigilariumPrefix,
                sigilariumTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                aquatic.tribe,
                "Aquatic",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.ReScrybedPrefix,
                reScrybedTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            Plugin.Log.LogInfo(
                $"Aquatic tribe pass: matched={matchedCards}, added={addedCards}, missing={missingCards}.");
        }

        internal static void ApplyUndeadTribeChanges(List<CardInfo> cards)
        {
            if (cards == null)
            {
                Plugin.Log.LogWarning("Undead tribe pass skipped: card list was null.");
                return;
            }

            var undead = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid &&
                     string.Equals(t.name, "undead", StringComparison.OrdinalIgnoreCase));

            if (undead == null)
            {
                Plugin.Log.LogWarning("Undead tribe pass skipped: Bundle of Totems Undead tribe was not found.");
                return;
            }

            // Bestiary Act 1 registrations.
            string[] bestiaryTargets =
            {
                ModIdentifiers.BestiaryPrefix + " BlackDog",
                ModIdentifiers.BestiaryPrefix + " Fetch",
                ModIdentifiers.BestiaryPrefix + " Brollachan",
                ModIdentifiers.BestiaryPrefix + " Empusa",
                ModIdentifiers.BestiaryPrefix + " EmpusaShifted",
                ModIdentifiers.BestiaryPrefix + " BoneClutter",
                ModIdentifiers.BestiaryPrefix + " Helhest",
                ModIdentifiers.BestiaryPrefix + " TheBlob",
                ModIdentifiers.BestiaryPrefix + " TheFlesh",
                ModIdentifiers.BestiaryPrefix + " GiftHorse",
                ModIdentifiers.BestiaryPrefix + " Handragora",
                ModIdentifiers.BestiaryPrefix + " Helfire"
            };

            // Bestiary Act 2 and Grimora registrations.
            string[] deadTargets =
            {
                // Act 2 registrations.
                "DeadNevernamed Adipocere",
                "DeadNevernamed Anchimayen",
                "DeadNevernamed Bhoot",
                "DeadNevernamed Bloodbag",
                "DeadNevernamed BloodbagFull",
                "DeadNevernamed CrookedWraith",
                "DeadNevernamed FearGorta",
                "DeadNevernamed Forevenant",
                "DeadNevernamed Ghost",
                "DeadNevernamed Gristle",
                "DeadNevernamed Hambone",
                "DeadNevernamed HodgePodge",
                "DeadNevernamed Jikininki",
                "DeadNevernamed Jumpscare",
                "DeadNevernamed MastersBones",
                "DeadNevernamed Mavka",
                "DeadNevernamed Necravager",
                "DeadNevernamed Necrophidius",
                "DeadNevernamed NecrophidiusGrimora",
                "DeadNevernamed Ossuary",
                "DeadNevernamed Pricolici",
                "DeadNevernamed Ribcage",
                "DeadNevernamed Shtriga",
                "DeadNevernamed Skelemagnus",
                "DeadNevernamed StrigoiMort",
                "DeadNevernamed StuffedCorpse",
                "DeadNevernamed ThePunishment",
                "DeadNevernamed Trenchfoot",
                "DeadNevernamed Unravelled",
                "DeadNevernamed Viscount",
                "DeadNevernamed Vrykolakas",
                "DeadNevernamed Wight",
                "DeadNevernamed Yorick",
                "DeadNevernamed Ziburinis",
                "DeadNevernamed ZombieRaider",

                // Grimora registrations.
                "DeadNevernamed AxeMurderer",
                "DeadNevernamed Babai",
                "DeadNevernamed Chochin",
                "DeadNevernamed Famine",
                "DeadNevernamed War",
                "DeadNevernamed Death",
                "DeadNevernamed Pestilence",
                "DeadNevernamed FleshPillar",
                "DeadNevernamed MrNeedlemouth",
                "DeadNevernamed SanguineSlime",
                "DeadNevernamed Speyeral",
                "DeadNevernamed Vitrioleuse",
                "DeadNevernamed ChiralCrawler",
                "DeadNevernamed DrClaphamLee",
                "DeadNevernamed GoreyGirl",
                "DeadNevernamed Pishacha",
                "DeadNevernamed TheBlobAct2",

                // Additional Act 1 card variants.
                "DeadNevernamed BoneClutterGrimora",
                "DeadNevernamed HandragoraAct2"
            };

            // LFTD registrations.
            string[] lftdTargets =
            {
                ModIdentifiers.LftdPrefix + "_Jiangshi",
                ModIdentifiers.LftdPrefix + "_Wisp"
            };

            // Sigilarium registrations, including alternate identities.
            string[] sigilariumTargets =
            {
                ModIdentifiers.SigilariumPrefix + " SpiritBeast",
                ModIdentifiers.SigilariumPrefix + " SapphireSkeleton",
                ModIdentifiers.SigilariumPrefix + " RubySkeleton",
                ModIdentifiers.SigilariumPrefix + " EmeraldSkeleton",
                ModIdentifiers.SigilariumPrefix + " VagrantSpirit",
                ModIdentifiers.SigilariumPrefix + " Endoskeleton",
                ModIdentifiers.SigilariumPrefix + " SkeletalBeast",
                ModIdentifiers.SigilariumPrefix + " UnnaturalCadaver",
                ModIdentifiers.SigilariumPrefix + " Mycodaver",
                ModIdentifiers.SigilariumPrefix + " PixelGrimora",
                ModIdentifiers.SigilariumPrefix + " RoyalPixel",
                ModIdentifiers.SigilariumPrefix + " PixelItemDeadHand"
            };

            // Bitty's Challenges.
            string[] bittyTargets =
            {
                "bitty_SkeletonParrot",
                "bitty_SkeletonPirate"
            };

            // Base-game registration.
            string[] vanillaTargets =
            {
                "DeadHand"
            };

            int matchedCards = 0;
            int addedCards = 0;
            int missingCards = 0;

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                ModIdentifiers.BestiaryGuid,
                ModIdentifiers.BestiaryPrefix,
                bestiaryTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                ModIdentifiers.BestiaryGuid,
                "DeadNevernamed",
                deadTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                ModIdentifiers.JsonLoaderGuid,
                ModIdentifiers.LftdPrefix,
                lftdTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                ModIdentifiers.SigilariumGuid,
                ModIdentifiers.SigilariumPrefix,
                sigilariumTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                "bitty45.inscryption.challenges",
                "bitty",
                bittyTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            ApplyTribeToTargets(
                cards,
                undead.tribe,
                "Undead",
                null,
                null,
                vanillaTargets,
                ref matchedCards,
                ref addedCards,
                ref missingCards);

            Plugin.Log.LogInfo($"Undead tribe pass: matched={matchedCards}, added={addedCards}, missing={missingCards}.");
        }

        internal static void ApplySquirrelTribeChanges(List<CardInfo> cards)
        {
            if (cards == null)
            {
                Plugin.Log.LogWarning("Squirrel tribe pass skipped: card list was null.");
                return;
            }

            string[] treeSquirrelTargets =
            {
                ModIdentifiers.SideDeckSelectorPrefix + "_TreeSquirrel"
            };

            int squirrelMatched = 0;
            int squirrelAdded = 0;
            int squirrelMissing = 0;

            ApplyTribeToTargets(
                cards,
                Tribe.Squirrel,
                "Squirrel",
                ModIdentifiers.SideDeckSelectorGuid,
                ModIdentifiers.SideDeckSelectorPrefix,
                treeSquirrelTargets,
                ref squirrelMatched,
                ref squirrelAdded,
                ref squirrelMissing);

            Plugin.Log.LogInfo(
                $"Squirrel tribe pass: matched={squirrelMatched}, added={squirrelAdded}, missing={squirrelMissing}.");

            if (!IsBotRodentTribeToSquirrelsEnabled())
            {
                Plugin.Log.LogInfo("BOT Rodent membership skipped: BOT is absent or its Squirrel setting is disabled.");
                return;
            }

            var rodent = TribeManager.NewTribes.FirstOrDefault(
                t => t.guid == ModIdentifiers.BundleOfTotemsGuid &&
                     string.Equals(t.name, "rodent", StringComparison.OrdinalIgnoreCase));

            if (rodent == null)
            {
                Plugin.Log.LogWarning("BOT Rodent membership skipped: Bundle of Totems Rodent tribe was not found.");
                return;
            }

            int rodentMatched = 0;
            int rodentAdded = 0;
            int rodentMissing = 0;

            ApplyTribeToTargets(
                cards,
                rodent.tribe,
                "Rodent",
                ModIdentifiers.SideDeckSelectorGuid,
                ModIdentifiers.SideDeckSelectorPrefix,
                treeSquirrelTargets,
                ref rodentMatched,
                ref rodentAdded,
                ref rodentMissing);

            Plugin.Log.LogInfo(
                $"Rodent tribe pass: matched={rodentMatched}, added={rodentAdded}, missing={rodentMissing}.");
        }

        private static void ApplyTribeToTargets(
                List<CardInfo> cards,
                Tribe tribe,
                string tribeName,
                string modGuid,
                string modPrefix,
                string[] targetNames,
                ref int matchedCards,
                ref int addedCards,
                ref int missingCards)
        {
            foreach (string internalName in targetNames)
            {
                var matches = cards
                    .Where(candidate =>
                        candidate != null &&
                        candidate.name == internalName &&
                        candidate.GetModTag() == modGuid &&
                        candidate.GetModPrefix() == modPrefix)
                    .ToList();

                if (matches.Count > 1)
                {
                    Plugin.Log.LogWarning($"Ambiguous {tribeName} card lookup: '{internalName}'. Skipping.");
                    continue;
                }

                if (matches.Count == 0)
                {
                    missingCards++;
                    continue;
                }

                var card = matches[0];
                matchedCards++;

                // Detach the tribe list before modifying it.
                card.tribes = card.tribes == null
                    ? new List<Tribe>()
                    : new List<Tribe>(card.tribes);

                if (!card.tribes.Contains(tribe))
                {
                    card.AddTribes(tribe);

                    if (card.tribes.Contains(tribe))
                        addedCards++;
                }

                if (!card.tribes.Contains(tribe))
                    Plugin.Log.LogWarning($"Failed to add {tribeName} tribe to '{internalName}'.");
            }
        }

        private static void RemoveTribeFromTarget(
            List<CardInfo> cards,
            string internalName,
            string modGuid,
            string modPrefix,
            Tribe tribe,
            string tribeName)
        {
            var matches = cards
                .Where(candidate =>
                    candidate != null &&
                    candidate.name == internalName &&
                    candidate.GetModTag() == modGuid &&
                    candidate.GetModPrefix() == modPrefix)
                .ToList();

            if (matches.Count != 1)
            {
                Plugin.Log.LogWarning(
                    $"Could not uniquely identify '{internalName}' for {tribeName} removal " +
                    $"(matches={matches.Count}). Skipping.");
                return;
            }

            var card = matches[0];

            if (card.tribes == null || !card.tribes.Contains(tribe))
            {
                Plugin.Log.LogInfo($"'{internalName}' already lacks {tribeName}; no correction needed.");
                return;
            }

            // Detach the tribe list before modifying it.
            card.tribes = new List<Tribe>(card.tribes);
            card.tribes.RemoveAll(t => t == tribe);

            if (card.tribes.Contains(tribe))
            {
                Plugin.Log.LogWarning($"Failed to remove {tribeName} from '{internalName}'.");
            }
            else
            {
                Plugin.Log.LogInfo($"Removed {tribeName} membership from '{internalName}'.");
            }
        }

        // Check the BOT config for whather squirrels should be rodents
        private static bool IsBotRodentTribeToSquirrelsEnabled()
        {
            if (!BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue(
                    ModIdentifiers.BundleOfTotemsGuid,
                    out var botPlugin) ||
                botPlugin?.Instance == null)
                return false;

            var config = botPlugin.Instance.Config;
            var matchingDefinitions = config.Keys
                .Where(definition =>
                    definition.Key.IndexOf("Rodent", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    definition.Key.IndexOf("Squirrel", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (matchingDefinitions.Count != 1)
            {
                Plugin.Log.LogWarning($"Could not uniquely identify BOT's Rodent/Squirrel config setting. Found {matchingDefinitions.Count} matching entries.");
                return false;
            }

            if (!config.TryGetEntry<bool>(matchingDefinitions[0], out var setting))
            {
                Plugin.Log.LogWarning("BOT's Rodent/Squirrel config setting was not a Boolean.");
                return false;
            }

            return setting.Value;
        }

    }


}


