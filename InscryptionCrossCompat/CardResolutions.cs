using DiskCardGame;
using InscryptionAPI.Card;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InscryptionCrossCompat
{
    internal static class CardResolutions
    {
        private const string BestiaryGuid = ModIdentifiers.BestiaryGuid;
        private const string BestiaryPrefix = ModIdentifiers.BestiaryPrefix;
        private const string JsonLoaderGuid = ModIdentifiers.JsonLoaderGuid;
        private const string LftdPrefix = ModIdentifiers.LftdPrefix;

        internal static List<CardInfo> Apply(List<CardInfo> cards)
        {
            if (cards == null)
                return cards;

            // Mergers and reworks
            ConfigureAhuizotl(cards);
            ConfigureAntlion(cards);
            ConfigureCactusCat(cards);
            ConfigureCamazotz(cards);
            ConfigureCheetah(cards);
            ConfigureGoose(cards);
            ConfigureKingCobra(cards);
            ConfigureLion(cards);
            ConfigureMongoose(cards);
            ConfigureTiger(cards);
            ConfigureFox(cards);

            // Name and description changes
            ConfigureCamelPair(cards);
            ConfigureBarghest(cards);
            ConfigureCuccoPair(cards);
            ConfigureSimpleNameUpdates(cards);

            return cards;
        }

        private static bool ConfigureAhuizotl(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Ahuizotl", JsonLoaderGuid, LftdPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Ahuizotl", BestiaryGuid, BestiaryPrefix);

            // Both registrations must exist for consolidation.
            if (canonical == null || duplicate == null)
                return true;

            // Resolve Carnivore through the ability registry
            if (!TryFindAbility(duplicate, "Carnivore", out Ability carnivore))
            {
                Plugin.Log.LogWarning("Skipping Ahuizotl consolidation: could not uniquely identify Bestiary's Carnivore ability.");
                return false;
            }

            // Add Carnivore if it isn't already present.
            bool addedCarnivore = false;

            if (!canonical.HasAbility(carnivore))
            {
                canonical.AddAbilities(carnivore);
                addedCarnivore = true;
            }

            // Set the canonical card's final cost.
            int previousBloodCost = canonical.BloodCost;
            int previousBonesCost = canonical.BonesCost;

            canonical.SetCost(bloodCost: 1, bonesCost: 4);

            // Retire the Bestiary registration.
            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Ahuizotl consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Ahuizotl");
            return true;
        }

        private static bool ConfigureAntlion(List<CardInfo> cards)
        {
            var larva = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Antlion", BestiaryGuid, BestiaryPrefix);
            var adult = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Antlion", JsonLoaderGuid, LftdPrefix);

            if (larva == null || adult == null)
            {
                return true;
            }

            // Frozen Away must already be present on the adult.
            if (!adult.HasAbility(Ability.IceCube))
            {
                Plugin.Log.LogWarning("Skipping Antlion consolidation: Frozen Away is missing from the adult.");
                return false;
            }

            // Locate the obsolete larva registration, if it still exists.
            var obsoleteMatches = cards
                .Where(card =>
                    card != null &&
                    card.name == ModIdentifiers.LftdPrefix + "_LarvaAntlion" &&
                    card.GetModTag() == JsonLoaderGuid &&
                    card.GetModPrefix() == LftdPrefix)
                .ToList();

            if (obsoleteMatches.Count > 1)
            {
                Plugin.Log.LogWarning("Multiple obsolete Antlion larva registrations found. Skipping consolidation.");
                return false;
            }

            var obsoleteLarva = obsoleteMatches.SingleOrDefault();

            // Configure the canonical larva.
            bool addedFledgling = false;

            if (!larva.HasAbility(Ability.Evolve))
            {
                larva.AddAbilities(Ability.Evolve);
                addedFledgling = true;
            }

            int previousBloodCost = larva.BloodCost;
            int previousBonesCost = larva.BonesCost;

            larva.SetCost(bloodCost: 1, bonesCost: 4);
            larva.SetEvolve(adult, 2);

            // Configure the canonical adult.
            bool addedAirborne = false;

            if (!adult.HasAbility(Ability.Flying))
            {
                adult.AddAbilities(Ability.Flying);
                addedAirborne = true;
            }

            bool renamed = adult.DisplayedNameEnglish != "Antlion Lacewing";

            if (renamed)
            {
                var mods = new List<CardModificationInfo>(adult.Mods);

                mods.Add(new CardModificationInfo
                {
                    nameReplacement = "Antlion Lacewing"
                });

                adult.Mods = mods;
            }

            string previousIceCubeTarget = adult.iceCubeParams?.creatureWithin?.name ?? "<none>";

            bool updatedIceCube = adult.iceCubeParams?.creatureWithin?.name != larva.name;

            if (updatedIceCube)
            {
                adult.SetIceCube(larva);
            }

            // Verify both configurations before retiring the old larva.
            bool larvaConfigured = larva.HasAbility(Ability.Evolve) && larva.BloodCost == 1 && larva.BonesCost == 4;

            bool adultConfigured =
                adult.DisplayedNameEnglish == "Antlion Lacewing" &&
                adult.HasAbility(Ability.Flying) &&
                adult.HasAbility(Ability.IceCube) &&
                adult.iceCubeParams?.creatureWithin?.name == larva.name;

            if (!larvaConfigured || !adultConfigured)
            {
                Plugin.Log.LogWarning("Antlion configuration verification failed. Keeping the obsolete larva registration.");
                return false;
            }

            // Retire the obsolete larva only after both configurations succeed.
            if (obsoleteLarva != null && !cards.Remove(obsoleteLarva))
            {
                Plugin.Log.LogWarning("Antlion configuration succeeded, but the obsolete larva could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Antlion");

            return true;
        }

        private static bool ConfigureCactusCat(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Cactus_Cat", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " CactusCat", BestiaryGuid, BestiaryPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            // Resolve Surging Quills from the source card.
            if (!TryFindAbility(duplicate, "Surging Quills", out Ability surgingQuills))
            {
                Plugin.Log.LogWarning("Skipping Cactus Cat consolidation: could not identify Surging Quills.");
                return false;
            }

            // Transfer Surging Quills.
            bool addedSurgingQuills = false;

            if (!canonical.HasAbility(surgingQuills))
            {
                canonical.AddAbilities(surgingQuills);
                addedSurgingQuills = true;
            }

            // Replace base-game Sharp Quills.
            bool removedSharpQuills = canonical.HasAbility(Ability.Sharp);

            if (removedSharpQuills)
            {
                canonical.RemoveBaseAbility(Ability.Sharp);
            }

            // Configure the intended cost.
            int previousBloodCost = canonical.BloodCost;

            canonical.SetCost(bloodCost: 2, bonesCost: 0);

            bool correctlyConfigured =
                canonical.HasAbility(surgingQuills) &&
                !canonical.HasAbility(Ability.Sharp) &&
                canonical.HasAbility(Ability.WhackAMole) &&
                canonical.BloodCost == 2 &&
                canonical.BonesCost == 0;

            if (!correctlyConfigured)
            {
                Plugin.Log.LogWarning("Cactus Cat configuration verification failed. Keeping the Bestiary duplicate.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Cactus Cat consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Cactus Cat");

            return true;
        }

        private static bool ConfigureCamazotz(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Camazotz", ModIdentifiers.BestiaryGuid, BestiaryPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Camazotz", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.LftdPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            // The variable stat supplies the card's entire attack.
            canonical.SetBaseAttackAndHealth(baseAttack: 0, baseHealth: 2);
            canonical.SetCost(bloodCost: 2, bonesCost: 0);

            // Retain Swooping Strike, but remove Touch of Death.
            canonical.RemoveBaseAbility(Ability.Deathtouch);

            // SetStatIcon also attaches the registered special behaviour.
            canonical.SetStatIcon(HalfSacrificesStat.Icon);

            bool configured =
                canonical.Attack == 0 &&
                canonical.Health == 2 &&
                canonical.BloodCost == 2 &&
                canonical.BonesCost == 0 &&
                canonical.SpecialStatIcon == HalfSacrificesStat.Icon &&
                canonical.SpecialAbilities.Contains(HalfSacrificesStat.BehaviourId) &&
                !canonical.HasAbility(Ability.Deathtouch);

            if (!configured)
            {
                Plugin.Log.LogWarning("Camazotz configuration verification failed. Keeping the LFTD duplicate.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Camazotz consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Camazotz");

            return true;
        }

        private static bool ConfigureCheetah(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Cheetah", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Cheetah", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.LftdPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            if (!TryFindAbility(duplicate, "Agile", out var agile))
            {
                Plugin.Log.LogWarning("Could not find Agile on LFTD Cheetah. Skipping consolidation.");
                return false;
            }

            if (!canonical.HasAbility(agile))
            {
                canonical.AddAbilities(agile);
            }

            bool hasAmbush = TryFindAbility(canonical, "Ambush", out var ambush) && canonical.HasAbility(ambush);

            bool configured =
                canonical.HasAbility(agile) &&
                hasAmbush &&
                canonical.Attack == 2 &&
                canonical.Health == 1 &&
                canonical.BloodCost == 2 &&
                canonical.BonesCost == 0;

            if (!configured)
            {
                Plugin.Log.LogWarning("Cheetah configuration verification failed. Keeping the LFTD duplicate.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Cheetah consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Cheetah");

            return true;
        }

        private static bool ConfigureGoose(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Goose", ModIdentifiers.BestiaryGuid, BestiaryPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Goose", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.LftdPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            bool hasFearsome = TryFindAbility(duplicate, "Fearsome", out var fearsome);
            bool hasWimpy = TryFindAbility(duplicate, "Wimpy", out var wimpy);

            if (!hasFearsome || !hasWimpy)
            {
                Plugin.Log.LogWarning("Could not find both Fearsome and Wimpy on LFTD Goose. Skipping consolidation.");
                return false;
            }

            if (!canonical.HasAbility(fearsome))
            {
                canonical.AddAbilities(fearsome);
            }

            if (!canonical.HasAbility(wimpy))
            {
                canonical.AddAbilities(wimpy);
            }

            canonical.SetBaseAttackAndHealth(baseAttack: 2, baseHealth: 1);
            canonical.SetCost(bloodCost: 1, bonesCost: 0);

            bool hasAnnoying = TryFindAbility(canonical, "Annoying", out var annoying) && canonical.HasAbility(annoying);

            bool configured =
                canonical.HasAbility(fearsome) &&
                canonical.HasAbility(wimpy) &&
                hasAnnoying &&
                canonical.Attack == 2 &&
                canonical.Health == 1 &&
                canonical.BloodCost == 1 &&
                canonical.BonesCost == 0 &&
                canonical.IsOfTribe(Tribe.Bird);

            if (!configured)
            {
                Plugin.Log.LogWarning("Goose configuration verification failed. Keeping the LFTD duplicate.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Goose consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }
            Plugin.Log.LogInfo("Successfully consolidated Goose");

            return true;
        }

        private static bool ConfigureKingCobra(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " KingCobra", ModIdentifiers.BestiaryGuid, BestiaryPrefix);

            var duplicate = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_KingCobra", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.LftdPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            if (!TryFindAbility(duplicate, "Toxin (Sickening)", out var toxin))
            {
                Plugin.Log.LogWarning("Could not find Toxin (Sickening) on LFTD King Cobra. Skipping consolidation.");
                return false;
            }

            if (!canonical.HasAbility(toxin))
            {
                canonical.AddAbilities(toxin);
            }

            canonical.SetBaseAttackAndHealth(baseAttack: 3, baseHealth: 4);
            canonical.SetCost(bloodCost: 3, bonesCost: 0);

            bool hasCommander = TryFindAbility(canonical, "Commander", out var commander) && canonical.HasAbility(commander);

            bool configured =
                canonical.HasAbility(toxin) &&
                hasCommander &&
                canonical.Attack == 3 &&
                canonical.Health == 4 &&
                canonical.BloodCost == 3 &&
                canonical.BonesCost == 0;

            if (!configured)
            {
                Plugin.Log.LogWarning("King Cobra configuration verification failed. Keeping the LFTD duplicate.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("King Cobra consolidation succeeded, but the duplicate could not be removed.");
                return false;
            }
            Plugin.Log.LogInfo("Successfully consolidated King King Cobra");

            return true;
        }

        private static bool ConfigureLion(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Lion", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Lion", BestiaryGuid, BestiaryPrefix);
            var lionCub = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Lion_Cub", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);

            if (duplicate == null || (canonical == null && lionCub == null))
            {
                return true;
            }

            if (canonical == null || lionCub == null)
            {
                Plugin.Log.LogWarning("Incomplete Some Felines Lion/Lion Cub registration pair. Skipping Lion consolidation.");
                return false;
            }

            if (lionCub.evolveParams?.evolution == null)
            {
                Plugin.Log.LogWarning("Could not find Lion Cub's evolution configuration. Skipping Lion consolidation.");
                return false;
            }

            // Verify the canonical card retains Pride.
            if (!TryFindAbility(canonical, "Pride", out var pride) ||
                !canonical.HasAbility(pride))
            {
                Plugin.Log.LogWarning("Could not find Pride on Some Felines Lion. Skipping consolidation.");
                return false;
            }

            // Resolve Trophy Hunter from Bestiary's Lion.
            if (!TryFindAbility(duplicate, "Trophy Hunter", out var trophyHunter))
            {
                Plugin.Log.LogWarning("Could not find Trophy Hunter on Bestiary Lion. Skipping consolidation.");
                return false;
            }

            // Transfer Trophy Hunter.
            bool addedTrophyHunter = false;

            if (!canonical.HasAbility(trophyHunter))
            {
                canonical.AddAbilities(trophyHunter);
                addedTrophyHunter = true;
            }

            // Configure final stats and cost.
            canonical.SetBaseAttackAndHealth(baseAttack: 4, baseHealth: 5);
            canonical.SetCost(bloodCost: 3, bonesCost: 2);


            // Reconnect Lion Cub to the updated canonical Lion.
            // Preserve its original evolution timing and any evolution-specific mods.
            var previousEvolution = lionCub.evolveParams.evolution;
            int evolutionTurns = lionCub.evolveParams.turnsToEvolve;

            var evolutionMods = new List<CardModificationInfo>(previousEvolution.Mods);

            lionCub.SetEvolve(canonical, evolutionTurns, evolutionMods);

            var evolvedLion = lionCub.evolveParams.evolution;

            bool canonicalConfigured =
                canonical.HasAbility(pride) &&
                canonical.HasAbility(trophyHunter) &&
                canonical.Attack == 4 &&
                canonical.Health == 5 &&
                canonical.BloodCost == 3 &&
                canonical.BonesCost == 2;

            bool evolutionConfigured =
                evolvedLion != null &&
                evolvedLion.name == canonical.name &&
                evolvedLion.Attack == canonical.Attack &&
                evolvedLion.Health == canonical.Health &&
                evolvedLion.BloodCost == canonical.BloodCost &&
                evolvedLion.BonesCost == canonical.BonesCost &&
                evolvedLion.HasAbility(pride) &&
                evolvedLion.HasAbility(trophyHunter);

            bool configured = canonicalConfigured && evolutionConfigured;

            if (!configured)
            {
                Plugin.Log.LogWarning("Lion configuration verification failed. Keeping the Bestiary duplicate.");
                return false;
            }

            canonical.portraitTex = duplicate.portraitTex;
            canonical.pixelPortrait = duplicate.pixelPortrait;

            // Retire Bestiary's Lion after successful verification.
            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Lion configuration succeeded, but the Bestiary duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Lion");

            return true;
        }

        private static bool ConfigureMongoose(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Mongoose", JsonLoaderGuid, LftdPrefix);

            var duplicate = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Mongoose", BestiaryGuid, BestiaryPrefix);

            if (canonical == null || duplicate == null)
            {                
                return true;
            }

            // Verify Made of Stone is retained on the canonical card.
            if (!TryFindAbility(canonical, "Made Of Stone", out var madeOfStone) ||
                !canonical.HasAbility(madeOfStone))
            {
                Plugin.Log.LogWarning("Made of Stone is missing from LFTD Mongoose. Skipping consolidation.");
                return false;
            }

            // Resolve Snakebite from Bestiary's Mongoose.
            if (!TryFindAbility(duplicate, "Snakebite", out var snakebite))
            {
                Plugin.Log.LogWarning("Could not find Snakebite on Bestiary Mongoose. Skipping consolidation.");
                return false;
            }

            // Transfer Snakebite.
            bool addedSnakebite = false;

            if (!canonical.HasAbility(snakebite))
            {
                canonical.AddAbilities(snakebite);
                addedSnakebite = true;
            }

            // Enforce the approved final stats and cost.
            canonical.SetBaseAttackAndHealth(baseAttack: 1, baseHealth: 3);
            canonical.SetCost(bloodCost: 0, bonesCost: 4);

            bool configured =
                canonical.HasAbility(madeOfStone) &&
                canonical.HasAbility(snakebite) &&
                canonical.Attack == 1 &&
                canonical.Health == 3 &&
                canonical.BloodCost == 0 &&
                canonical.BonesCost == 4;

            if (!configured)
            {
                Plugin.Log.LogWarning("Mongoose configuration verification failed. Keeping the Bestiary duplicate.");
                return false;
            }

            // Retire Bestiary's Mongoose after successful verification.
            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Mongoose configuration succeeded, but the Bestiary duplicate could not be removed.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Mongoose");
            return true;
        }

        private static bool ConfigureTiger(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Tiger", JsonLoaderGuid, LftdPrefix);
            var duplicate = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Tiger", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);

            if (canonical == null || duplicate == null)
            {
                return true;
            }

            if (!TryFindAbility(canonical, "Bully", out var bully) ||
                !canonical.HasAbility(bully))
            {
                Plugin.Log.LogWarning("Could not verify Bully on LFTD Tiger. Skipping Tiger consolidation.");
                return false;
            }

            if (!TryFindAbility(duplicate, "Brazen", out var brazen))
            {
                Plugin.Log.LogWarning("Could not find Brazen on Some Felines Tiger. Skipping Tiger consolidation.");
                return false;
            }

            if (duplicate.portraitTex == null)
            {
                Plugin.Log.LogWarning("Some Felines Tiger has no portrait texture. Skipping Tiger consolidation.");
                return false;
            }

            if (!canonical.HasAbility(brazen))
            {
                canonical.AddAbilities(brazen);
            }

            // Transfer the Some Felines portrait.
            canonical.portraitTex = duplicate.portraitTex;

            bool configured =
                canonical.HasAbility(bully) &&
                canonical.HasAbility(brazen) &&
                canonical.Attack == 4 &&
                canonical.Health == 4 &&
                canonical.BloodCost == 3 &&
                canonical.BonesCost == 0 &&
                canonical.portraitTex == duplicate.portraitTex;

            if (!configured)
            {
                Plugin.Log.LogWarning("Tiger consolidation failed verification. The duplicate registration will be retained.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Could not retire Some Felines Tiger registration.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully consolidated Tiger");

            return true;
        }

        private static bool ConfigureFox(List<CardInfo> cards)
        {
            var canonical = FindUniqueCard(
                cards,
                ModIdentifiers.SigilariumPrefix + " Fox",
                ModIdentifiers.SigilariumGuid,
                ModIdentifiers.SigilariumPrefix);

            var duplicate = FindUniqueCard(
                cards,
                ModIdentifiers.LftdPrefix + "_Fox",
                JsonLoaderGuid,
                LftdPrefix);

            if (canonical == null || duplicate == null)
                return false;

            // Resolve Thief from LFTD's Fox.
            if (!TryFindAbility(duplicate, "Thief", out var thief))
            {
                Plugin.Log.LogWarning("Could not identify Thief on LFTD Fox. Skipping Fox consolidation.");
                return false;
            }

            // Transfer Thief to Bestiary fox.
            bool addedThief = false;

            if (!canonical.HasAbility(thief))
            {
                canonical.AddAbilities(thief);
                addedThief = true;
            }

            // Preserve LFTD Fox's acquisition categories.
            // (Otherwise the canonical card is still only available from the stump -> kit -> evolve route)
            bool hadChoiceNode = duplicate.metaCategories.Contains(CardMetaCategory.ChoiceNode);
            bool hadTraderOffer = duplicate.metaCategories.Contains(CardMetaCategory.TraderOffer);

            if (hadChoiceNode)
            {
                canonical.AddMetaCategories(CardMetaCategory.ChoiceNode);
            }

            if (hadTraderOffer)
            {
                canonical.AddMetaCategories(CardMetaCategory.TraderOffer);
            }

            bool configured =
                canonical.HasAbility(thief) &&
                (!hadChoiceNode || canonical.metaCategories.Contains(CardMetaCategory.ChoiceNode)) &&
                (!hadTraderOffer || canonical.metaCategories.Contains(CardMetaCategory.TraderOffer));

            if (!configured)
            {
                Plugin.Log.LogWarning("Fox consolidation failed verification. Keeping LFTD Fox.");
                return false;
            }

            if (!cards.Remove(duplicate))
            {
                Plugin.Log.LogWarning("Fox configuration succeeded, but LFTD Fox could not be retired.");
                return false;
            }

            Plugin.Log.LogInfo(
                $"Consolidated Fox: canonical='{canonical.name}', " +
                $"removed='{duplicate.name}', " +
                $"Thief added={addedThief}, " +
                $"ChoiceNode preserved={hadChoiceNode}, " +
                $"TraderOffer preserved={hadTraderOffer}.");

            return true;
        }

        private static CardInfo FindUniqueCard(
            List<CardInfo> cards,
            string internalName,
            string modGuid,
            string modPrefix)
        {
            var matches = cards
                .Where(card =>
                    card != null &&
                    card.name == internalName &&
                    card.GetModTag() == modGuid &&
                    card.GetModPrefix() == modPrefix)
                .ToList();

            if (matches.Count > 1)
            {
                Plugin.Log.LogWarning($"Ambiguous card lookup: name='{internalName}', " +
                    $"modGuid='{modGuid}', prefix='{modPrefix}', " +
                    $"matches={matches.Count}");

                return null;
            }

            return matches.Count == 1 ? matches[0] : null;
        }

        private static bool ConfigureCamelPair(List<CardInfo> cards)
        {
            var bactrianCamel = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Camel", BestiaryGuid, BestiaryPrefix);
            var dromedary = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Camel", JsonLoaderGuid, LftdPrefix);

            if (bactrianCamel == null || dromedary == null)
            {
                return true;
            }

            // Swap portraits to make sure the names match the kind of camel displayed.
            // (It was either this or swap the sigils, cost, and stats)
            var bactrianPortrait = bactrianCamel.portraitTex;
            var dromedaryPortrait = dromedary.portraitTex;

            if (bactrianPortrait == null || dromedaryPortrait == null)
            {
                Plugin.Log.LogWarning("One or both Camel registrations have no portrait. Skipping Camel configuration.");
                return false;
            }

            if (!TryFindAbility(bactrianCamel, "Resilient", out var resilient) ||
                !bactrianCamel.HasAbility(resilient) ||
                !TryFindAbility(dromedary, "Blinding Strike", out var blindingStrike) ||
                !dromedary.HasAbility(blindingStrike))
            {
                Plugin.Log.LogWarning("Could not verify the original Camel abilities. Skipping Camel configuration.");
                return false;
            }

            bool renamedBactrian = TryRenameCard(cards, ModIdentifiers.BestiaryPrefix + " Camel", BestiaryGuid, BestiaryPrefix, "Bactrian Camel");
            bool renamedDromedary = TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Camel", JsonLoaderGuid, LftdPrefix, "Dromedary");

            if (!renamedBactrian || !renamedDromedary)
                return false;

            // Exchange portraits.
            bactrianCamel.portraitTex = dromedaryPortrait;
            dromedary.portraitTex = bactrianPortrait;

            bool configured =
                bactrianCamel.name == ModIdentifiers.BestiaryPrefix + " Camel" &&
                bactrianCamel.DisplayedNameEnglish == "Bactrian Camel" &&
                bactrianCamel.portraitTex == dromedaryPortrait &&
                bactrianCamel.Attack == 3 &&
                bactrianCamel.Health == 3 &&
                bactrianCamel.BloodCost == 3 &&
                bactrianCamel.BonesCost == 0 &&
                bactrianCamel.HasAbility(resilient) &&
                bactrianCamel.tribes.Contains(Tribe.Hooved) &&

                dromedary.name == ModIdentifiers.LftdPrefix + "_Camel" &&
                dromedary.DisplayedNameEnglish == "Dromedary" &&
                dromedary.portraitTex == bactrianPortrait &&
                dromedary.Attack == 1 &&
                dromedary.Health == 4 &&
                dromedary.BloodCost == 2 &&
                dromedary.BonesCost == 0 &&
                dromedary.HasAbility(blindingStrike) &&
                dromedary.tribes.Contains(Tribe.Hooved);

            if (!configured)
            {
                Plugin.Log.LogWarning("Camel configuration failed verification.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully configured Bactrian Camel and Dromedary: portraits exchanged; original mechanics preserved.");

            return true;
        }

        private static bool ConfigureBarghest(List<CardInfo> cards)
        {
            var barghest = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Chupacabra", JsonLoaderGuid, LftdPrefix);
            var bestiaryChupacabra = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Chupacabra", BestiaryGuid, BestiaryPrefix);

            // Only distinguish the LFTD card when Bestiary's Chupacabra is also loaded.
            if (barghest == null || bestiaryChupacabra == null)
            {
                if (barghest != null)
                {
                    Plugin.Log.LogInfo("No competing Bestiary Chupacabra found; retaining LFTD Chupacabra display name and description.");
                }

                return true;
            }

            if (!TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Chupacabra", JsonLoaderGuid, LftdPrefix, "Barghest"))
            {
                return false;
            }

            barghest.description = "A savage hound that knows no master; It devours friend and foe alike.";

            bool hasWildHunger = TryFindAbility(barghest, "Wild hunger", out var wildHunger) && barghest.HasAbility(wildHunger);

            bool configured =
                barghest.name == ModIdentifiers.LftdPrefix + "_Chupacabra" &&
                barghest.DisplayedNameEnglish == "Barghest" &&
                barghest.description == "A savage hound that knows no master; It devours friend and foe alike." &&
                barghest.Attack == 1 &&
                barghest.Health == 1 &&
                barghest.BloodCost == 1 &&
                barghest.BonesCost == 0 &&
                barghest.metaCategories.Contains(CardMetaCategory.Rare) &&
                barghest.tribes.Contains(Tribe.Canine) &&
                hasWildHunger;

            if (!configured)
            {
                Plugin.Log.LogWarning("Barghest configuration failed verification.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully configured Barghest: display name and description updated; original mechanics preserved.");

            return true;
        }

        private static bool ConfigureCuccoPair(List<CardInfo> cards)
        {
            var cucco = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Chicken", BestiaryGuid, BestiaryPrefix);
            var cuccoSwarm = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " ChickenSwarm", BestiaryGuid, BestiaryPrefix);

            if (cucco == null && cuccoSwarm == null)
            {
                return true;
            }

            if (cucco == null || cuccoSwarm == null)
            {
                Plugin.Log.LogWarning("Incomplete Bestiary Chicken transformation pair. Skipping Cucco configuration.");
                return false;
            }

            var lftdChicken = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Chicken", JsonLoaderGuid, LftdPrefix);
            var apChicken = FindUniqueCard(cards, ModIdentifiers.ApPrefix + "_Chicken", ModIdentifiers.AtsModTag, ModIdentifiers.ApPrefix);

            string expectedCuccoName = cucco.DisplayedNameEnglish;
            string expectedCuccoSwarmName = cuccoSwarm.DisplayedNameEnglish;

            // Verify the original transformation abilities.
            if (!TryFindAbility(cucco, "Twister", out var twister) ||
                !cucco.HasAbility(twister) ||
                !TryFindAbility(cuccoSwarm, "Transformer", out var transformer) ||
                !cuccoSwarm.HasAbility(transformer) ||
                !TryFindAbility(cuccoSwarm, "Trifurcated Strike", out var trifurcatedStrike) ||
                !cuccoSwarm.HasAbility(trifurcatedStrike))
            {
                Plugin.Log.LogWarning("Could not verify the original Cucco abilities. Skipping Cucco configuration.");
                return false;
            }

            // Rename the Bestiary Chicken family only when a conflicting Chicken exists.
            if (lftdChicken != null || apChicken != null)
            {
                bool renamedCucco = TryRenameCard(cards, ModIdentifiers.BestiaryPrefix + " Chicken", BestiaryGuid, BestiaryPrefix, "Cucco");

                bool renamedCuccoSwarm = TryRenameCard(cards, ModIdentifiers.BestiaryPrefix + " ChickenSwarm", BestiaryGuid, BestiaryPrefix, "Cucco Swarm");

                if (!renamedCucco || !renamedCuccoSwarm)
                    return false;

                expectedCuccoName = "Cucco";
                expectedCuccoSwarmName = "Cucco Swarm";
            }
            else
            {
                Plugin.Log.LogInfo("No competing Chicken registration found; retaining Bestiary Chicken display names.");
            }

            // Explicitly configure both directions of the transformation cycle.
            // If we dont do this, the transformed card can have outdate info
            cucco.SetExtendedProperty("TwisterTransformation", cuccoSwarm.name);

            cuccoSwarm.SetExtendedProperty("CustomTransformerTransformation", cucco.name);

            bool configured =
                cucco.name == ModIdentifiers.BestiaryPrefix + " Chicken" &&
                cucco.DisplayedNameEnglish == expectedCuccoName &&
                cucco.Attack == 1 &&
                cucco.Health == 4 &&
                cucco.BloodCost == 2 &&
                cucco.BonesCost == 0 &&
                cucco.tribes.Contains(Tribe.Bird) &&
                cucco.HasAbility(twister) &&

                cuccoSwarm.name == ModIdentifiers.BestiaryPrefix + " ChickenSwarm" &&
                cuccoSwarm.DisplayedNameEnglish == expectedCuccoSwarmName &&
                cuccoSwarm.Attack == 1 &&
                cuccoSwarm.Health == 4 &&
                cuccoSwarm.BloodCost == 2 &&
                cuccoSwarm.BonesCost == 0 &&
                cuccoSwarm.tribes.Contains(Tribe.Bird) &&
                cuccoSwarm.HasAbility(transformer) &&
                cuccoSwarm.HasAbility(trifurcatedStrike);

            if (!configured)
            {
                Plugin.Log.LogWarning("Cucco configuration failed verification.");
                return false;
            }

            Plugin.Log.LogInfo("Successfully configured Cucco and Cucco Swarm.");

            return true;
        }



        private static bool ConfigureSimpleNameUpdates(List<CardInfo> cards)
        {
            bool configured = true;

            // LFTD Automaton vs vanilla Act 3 Automaton, which some mods may introduce to KCM
            var lftdAutomaton = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Automaton", JsonLoaderGuid, LftdPrefix);
            if (lftdAutomaton != null)
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Automaton", JsonLoaderGuid, LftdPrefix, "Rusted Construct");
            }

            // LFTD Fisher Cat (which is not a cat) vs Some Felines Fishing Cat (which is).
            var someFelinesFishingCat = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_FishingCat", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);
            var lftdFisher = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_FisherCat", JsonLoaderGuid, LftdPrefix);
            if(someFelinesFishingCat != null && lftdFisher != null)
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_FisherCat", JsonLoaderGuid, LftdPrefix, "Fisher");
                configured &= TryUpdateDescription(cards, ModIdentifiers.LftdPrefix + "_FisherCat", JsonLoaderGuid, LftdPrefix, "Fisher",
                    "The relentless fisher, undeterred by the prickliest of foes.");

            }

            // LFTD Chicken vs Bestiary Chichen/Chicken Swarm vs AP Chicken
            // Note that only the LFTD Chicken is renamed here - the other two need some slightly more complex treatment in their own method
            var lftdChicken = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Chicken", JsonLoaderGuid, LftdPrefix);
            var bestiaryChicken = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Chicken", BestiaryGuid, BestiaryPrefix);
            var apChicken = FindUniqueCard(cards, ModIdentifiers.ApPrefix + "_Chicken", ModIdentifiers.AtsModTag, ModIdentifiers.ApPrefix);

            if (lftdChicken != null && (bestiaryChicken != null || apChicken != null))
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Chicken", JsonLoaderGuid, LftdPrefix, "Rooster");
            }

            // If other similar-looking crabs are present, rename the ones just named "Crab" to something more specific 
            // so that they don't feel odd together
            var lftdCrab = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Crab", JsonLoaderGuid, LftdPrefix);
            var bestiaryCrab = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Crab", BestiaryGuid, BestiaryPrefix);
            var fiddlerCrab = FindUniqueCard(cards, ModIdentifiers.ReScrybedPrefix + "_FiddlerCrab", ModIdentifiers.JsonLoaderGuid, ModIdentifiers.ReScrybedPrefix);
            var jonahCrab = FindUniqueCard(cards, "re_Jonah_Crab", ModIdentifiers.RegionExpansionsGuid, ModIdentifiers.RegionExpansionsPrefix);

            bool hasAdditionalCrabVariant = fiddlerCrab != null || jonahCrab != null;
            bool shouldDisambiguateCrabs = (lftdCrab != null && bestiaryCrab != null) || ((lftdCrab != null || bestiaryCrab != null) && hasAdditionalCrabVariant);

            if (shouldDisambiguateCrabs)
            {
                if (lftdCrab != null)
                {
                    configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Crab", JsonLoaderGuid, LftdPrefix, "Shore Crab");
                }

                if (bestiaryCrab != null)
                {
                    configured &= TryRenameCard(cards, ModIdentifiers.BestiaryPrefix + " Crab", BestiaryGuid, BestiaryPrefix, "Rock Crab");
                }
            }
            else if (lftdCrab != null || bestiaryCrab != null)
            {
                Plugin.Log.LogInfo("No competing Crab registration found; retaining original display names.");
            }

            // LFTD Leopard vs Some Felines Leopard
            var lftdLeopard = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Leopard", JsonLoaderGuid, LftdPrefix);
            var someFelinesLeopard = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Leopard", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);

            if (lftdLeopard != null && someFelinesLeopard != null)
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Leopard", JsonLoaderGuid, LftdPrefix, "Panther");

                configured &= TryUpdateDescription(cards, ModIdentifiers.LftdPrefix + "_Leopard", JsonLoaderGuid, LftdPrefix, "Panther", 
                    "The ferocious panther. Born with an insatiable hunger.");
            }
            else if (lftdLeopard != null)
            {
                Plugin.Log.LogInfo("No competing Some Felines Leopard found; retaining LFTD Leopard display name and description.");
            }

            // LFTD Lynx vs Some Felins Lynx
            var lftdLynx = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Lynx", JsonLoaderGuid, LftdPrefix);
            var someFelinesLynx = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Lynx", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);

            if (lftdLynx != null && someFelinesLynx != null)
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Lynx", JsonLoaderGuid, LftdPrefix, "Catamount");
                configured &= TryUpdateDescription(cards, ModIdentifiers.LftdPrefix + "_Lynx", JsonLoaderGuid, LftdPrefix, "Catamount",
                    "The solitary catamount. Attacks with its sharp claws and teeth.");
            }
            else if (lftdLynx != null)
            {
                Plugin.Log.LogInfo("No competing Some Felines Lynx found; retaining LFTD Lynx display name and description.");
            }

            // Bestiary Skinwalker (which is the traditional shapeshifting shaman) vs LFTD Skinwalker (which is literally walking skins)
            var bestiarySkinwalker = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Skinwalker", BestiaryGuid, BestiaryPrefix);
            var lftdSkinwalker = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Skinwalker", JsonLoaderGuid, LftdPrefix);

            if (bestiarySkinwalker != null && lftdSkinwalker != null)
            {
                configured &= TryRenameCard(cards, ModIdentifiers.BestiaryPrefix + " Skinwalker", BestiaryGuid, BestiaryPrefix, "Patchwork");
                configured &= TryUpdateDescription(cards, ModIdentifiers.BestiaryPrefix + " Skinwalker", BestiaryGuid, BestiaryPrefix, "Patchwork",
                    "It bears many faces, hanging limply off its bones.");
            }
            else if (bestiarySkinwalker != null)
            {
                Plugin.Log.LogInfo("No competing LFTD Skinwalker found; retaining Bestiary Skinwalker display name and description.");
            }

            // LFTD Lion vs Bestiary Lion vs Some Felines Lion.  Only LFTD is renamed here - the other two are consolidated.
            var lftdLion = FindUniqueCard(cards, ModIdentifiers.LftdPrefix + "_Lion", JsonLoaderGuid, LftdPrefix);
            var bestiaryLion = FindUniqueCard(cards, ModIdentifiers.BestiaryPrefix + " Lion", BestiaryGuid, BestiaryPrefix);
            var someFelinesLion = FindUniqueCard(cards, ModIdentifiers.SomeFelinesPrefix + "_Lion", JsonLoaderGuid, ModIdentifiers.SomeFelinesPrefix);

            if (lftdLion != null && (bestiaryLion != null || someFelinesLion != null))
            {
                configured &= TryRenameCard(cards, ModIdentifiers.LftdPrefix + "_Lion", JsonLoaderGuid, LftdPrefix, "Pridelord");
            }
            else if (lftdLion != null)
            {
                Plugin.Log.LogInfo("No competing Lion registration found; retaining LFTD Lion display name.");
            }

            if (configured)
            {
                Plugin.Log.LogInfo("Successfully applied the simple name and description updates.");
            }

            return configured;
        }

        private static bool TryRenameCard(
            List<CardInfo> cards,
            string internalName,
            string guid,
            string prefix,
            string newDisplayName)
        {
            var card = FindUniqueCard(cards, internalName, guid, prefix);

            if (card == null)
            {
                Plugin.Log.LogWarning($"Could not find card '{internalName}' Skipping rename to '{newDisplayName}'.");
                return false;
            }

            string previousName = card.DisplayedNameEnglish;
            card.SetDisplayedName(newDisplayName);

            bool configured = card.name == internalName && card.DisplayedNameEnglish == newDisplayName;

            if (!configured)
            {
                Plugin.Log.LogWarning($"Failed to rename '{internalName}' to '{newDisplayName}'.");
                return false;
            }

            Plugin.Log.LogInfo($"Renamed '{previousName}' to '{newDisplayName}' (internal name: '{card.name}').");
            return true;
        }

        private static bool TryUpdateDescription(
            List<CardInfo> cards,
            string internalName,
            string guid,
            string prefix,
            string expectedDisplayName,
            string newDescription)
        {
            var card = FindUniqueCard(cards, internalName, guid, prefix);

            if (card == null ||
                card.DisplayedNameEnglish != expectedDisplayName)
            {
                Plugin.Log.LogWarning($"Could not verify '{expectedDisplayName}' before updating its description.");
                return false;
            }

            card.description = newDescription;

            bool configured = card.description == newDescription;

            if (configured)
            {
                Plugin.Log.LogInfo($"Updated description for '{expectedDisplayName}'.");
            }
            else
            {
                Plugin.Log.LogWarning($"Failed to update description for '{expectedDisplayName}'.");
            }

            return configured;
        }

        private static bool TryFindAbility(CardInfo sourceCard, string abilityName, out Ability result)
        {
            result = default(Ability);

            if (sourceCard == null)
                return false;

            var sourceAbilities = sourceCard.Abilities;

            var matches = sourceAbilities
                .Where(ability => string.Equals(
                    AbilitiesUtil.GetInfo(ability)?.rulebookName,
                    abilityName,
                    StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();

            if (matches.Count != 1)
            {
                string availableAbilities = string.Join(", ",
                    sourceAbilities.Select(ability =>
                    {
                        var info = AbilitiesUtil.GetInfo(ability);
                        return $"{info?.rulebookName ?? "<unregistered>"} [{ability}]";
                    }));

                Plugin.Log.LogWarning($"Could not uniquely identify ability: " +
                    $"card='{sourceCard.name}', " +
                    $"ability='{abilityName}', " +
                    $"matches={matches.Count}, " +
                    $"available=[{availableAbilities}]");

                return false;
            }

            result = matches[0];
            return true;
        }
    }


}
