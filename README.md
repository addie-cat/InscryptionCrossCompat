# Inscryption Cross-Compat

Inscryption Cross-Compat provides compatibility fixes and content adjustments across several other Inscryption mods. 
It helps keep card registrations, tribe memberships, and ability display names consistent when multiple mods are installed together.
This mod is intended for play in KCM, but should work just fine though all acts.  Has not been tested with P03 in KCM or GrimoraMod, but shouldn't break anything.

## Features

- **Duplicate Card Resolution:** Resolves known duplicate or overlapping card registrations. Cards with the same name or that represent the same creature are either differentiated from one another or consolidated into a single card, preserving as many of the unique features of each as possible.
- **Tribe Adjustments:** Updates tribe memberships to improve compatibility between modded cards and tribes.
- **Duplicate Sigil Resolution:** Renames sigils that share names between mods in order to differentiate them.
- **Flexible Dependencies:** All supported mod integrations are optional - changes are only applied when the relevant mods and card registrations are available.

## Requirements

- Inscryption
- BepInEx
- [InscryptionAPI](https://thunderstore.io/c/inscryption/p/API_dev/API/)

InscryptionAPI is a required dependency and will be installed automatically by supported mod managers.

## Supported Integrations

The following mods provide optional content that Cross-Compat can recognize and modify:

- **[Nevernamed's Bestiary](https://thunderstore.io/c/inscryption/p/Nevernamed/Nevernameds_Bestiary/)**
	- Consolidates overlapping creature registrations with Legends From the Darkness and Some Felines.
	- Adds Bestiary cards to Bundle of Totems' Feline, Aquatic, and Undead tribes, as well as a few additions to Sigilarium's Crustacean tribe.
	- Renames some cards to distinguish overlapping identities.
<!-- -->
- **[Nevernamed's Sigilarium](https://thunderstore.io/c/inscryption/p/Nevernamed/Nevernameds_Sigilarium/)**
	- Provides the Crustacean tribe to compatible Legends From the Darkness and ReScribed cards.
	- When Bundle of Totems is installed, unifies their separate Rodent tribes into a single functional tribe.
<!-- -->
- **[Legends From the Darkness](https://thunderstore.io/c/inscryption/p/Inscryption_LFTD/Legends_From_The_Darkness/)**
	- Consolidates overlapping creature registrations with Nevernamed's Bestiary and Some Felines.
	- Adds cards to Sigilarium's Crustacean tribe and Bundle of Totems' Aquatic and Undead tribes.
	- Renames certain cards to distinguish overlapping identities.
<!-- -->
- **[Some Felines](https://thunderstore.io/c/inscryption/p/liirects/Some_Felines/)**
	- Consolidates overlapping creature registrations with Nevernamed's Bestiary and Legends from the Darkness
<!-- -->
- **[Bundle of Totems](https://thunderstore.io/c/inscryption/p/Lily/Bundle_Of_Totems/)**
	- Provides the Feline, Aquatic, Undead, and Rodent tribes to additional creatures from other mods.
	- When installed alongside Sigilarium, the Rodent tribes from each are unified into a single tribe.
	- If "Add Rodent Tribe To Squirrels" is enabled, also add that tribe to Side Deck Selector's Tree Squirrel.
<!-- -->
- **[ReScribed](https://thunderstore.io/c/inscryption/p/Team_ReBaloed/ReScribed/)**
	- Adds 1 card (Fiddler Crab) to Sigilarium's Crustacean tribe and Bundle of Totems' Aquatic tribe.
<!-- -->
- **[Side Deck Selector](https://thunderstore.io/c/inscryption/p/Infiniscryption/Side_Deck_Selector/)**
	- Adds the vanilla Squirrel tribe to Tree Squirrel.
	- When Bundle of Totems' "Add Rodent Tribe To Squirrels" setting is enabled, also adds its Rodent tribe.
<!-- -->
- **[Bitty's Challenges](https://thunderstore.io/c/inscryption/p/bitty45/BittysChallenges/)**
	- Adds 2 cards (Skeleton Parrot and Skeleton Pirate) to Bundle of Totems' Undead tribe.
<!-- -->
- **[Region Expansions](https://thunderstore.io/c/inscryption/p/Void_Slime/Region_Expansions/)**
	- Makes one small adjustment, removing the Crustacean tribe from Rock Mussel.
<!-- -->
- **[All The Sigils](https://thunderstore.io/c/inscryption/p/AllTheSigils/All_The_Sigils/)**
	- Renames 2 sigils that have overlapping names with Nevernamed's Sigilarium (Giant -> Lunker and Burning -> Burning Spirit)

## Full Integration Details

### Tribe Integrations
#### Nevernamed's Bestiary Tribe Changes
If Bundle of Totems is installed together with Bestiary, the following tribe adjustments are made:
<details>
  <summary>Feline</summary>
  <ul>
    <li>Added to Beast of Exmoor</li>
    <li>Added to Bobcat</li>
    <li>Added to Cactus Cat</li>
    <li>Added to Caracal</li>
    <li>Added to Copycat</li>
    <li>Added to Cowardly Lion</li>
    <li>Added to Curly Legged Cat</li>
    <li>Added to Fishing Cat (and it's alt form)</li>
    <li>Added to Lion</li>
    <li>Added to Sphinx and Sphinx Cub</li>
  </ul>
</details>

<details>
  <summary>Undead</summary>
  <ul>
    <li>Act 1 / KCM</li>
    <ul>
      <li>Added to Black Dog</li>
      <li>Added to Fetch</li>
      <li>Added to Brollachan</li>
      <li>Added to Empusa (and it's alt form)</li>
      <li>Added to Bone Clutter</li>
      <li>Added to Helhest</li>
      <li>Added to The Blob</li>
      <li>Added to The Flesh</li>
      <li>Added to Gift Horse</li>
      <li>Added to Handragora</li>
      <li>Added to Helfire</li>
      <li>Added to Adipocere</li>
    </ul>
    <li>Act 2</li>
    <ul>
      <li>Added to Adipocere</li>
      <li>Added to Anchimayen</li>
      <li>Added to AxeMurderer</li>
      <li>Added to Babai</li>
      <li>Added to Bhoot</li>
      <li>Added to Bloodbag (and it's alt form)</li>
      <li>Added to Bone Clutter</li>
      <li>Added to Chiral Crawler</li>
      <li>Added to Chochin</li>
      <li>Added to Crooked Wraith</li>
      <li>Added to Death</li>
      <li>Added to Dr Clapham Lee</li>
      <li>Added to Famine</li>
      <li>Added to Fear Gorta</li>
      <li>Added to Flesh Pillar</li>
      <li>Added to Forevenant</li>
      <li>Added to Ghost</li>
      <li>Added to Gorey Girl</li>
      <li>Added to Gristle</li>
      <li>Added to Hambone</li>
      <li>Added to Handragora"
      <li>Added to Hodge Podge</li>
      <li>Added to Jikininki</li>
      <li>Added to Jumpscare</li>
      <li>Added to Masters Bones</li>
      <li>Added to Mavka</li>
      <li>Added to Mr Needlemouth</li>
      <li>Added to Necravager</li>
      <li>Added to Necrophidius</li>
      <li>Added to Ossuary</li>
      <li>Added to Pestilence</li>
      <li>Added to Pishacha</li>
      <li>Added to Pricolici</li>
      <li>Added to Ribcage</li>
      <li>Added to Sanguine Slime</li>
      <li>Added to Shtriga</li>
      <li>Added to Skelemagnus</li>
      <li>Added to Speyeral</li>
      <li>Added to Strigoi Mort</li>
      <li>Added to Stuffed Corpse</li>
      <li>Added to The Blob</li>
      <li>Added to The Punishment</li>
      <li>Added to Trenchfoot</li>
      <li>Added to Unravelled</li>
      <li>Added to Viscount</li>
      <li>Added to Vitrioleuse</li>
      <li>Added to Vrykolakas</li>
      <li>Added to War</li>
      <li>Added to Wight</li>
      <li>Added to Yorick</li>
      <li>Added to Ziburinis</li>
      <li>Added to Zombie Raider</li>
    </ul>
  </ul>
</details>
<details>
<summary>Aquatic</summary>
  <ul>
    <li>Act 1 / KCM</li>
    <ul>
      <li> Added to Ahuizotl</li>
      <li> Added to Alligator Gar</li>
      <li> Added to Anemone</li>
      <li> Added to Angel Shark</li>
      <li> Added to Archerfish</li>
      <li> Added to Bakunawa</li>
      <li> Added to Barnacle</li>
      <li> Added to Beached Whale</li>
      <li> Added to Blue Whale</li>
      <li> Added to Blue Ringed</li>
      <li> Added to Bluebottle</li>
      <li> Added to Bobbit Worm</li>
      <li> Added to Box Jelly</li>
      <li> Added to Brine  Shrimp</li>
      <li> Added to Candiru</li>
      <li> Added to Charybdis</li>
      <li> Added to Cockle</li>
      <li> Added to Coinchenn</li>
      <li> Added to Colossal Squid</li>
      <li> Added to Cone Snail</li>
      <li> Added to Copepod</li>
      <li> Added to Coral</li>
      <li> Added to Crayfish (and its alt form)</li>
      <li> Added to Deepstaria</li>
      <li> Added to Dolphin</li>
      <li> Added to Fangtooth</li>
      <li> Added to FireflySquid</li>
      <li> Added to FlyingFish</li>
      <li> Added to Glochidium</li>
      <li> Added to Hafgufa</li>
      <li> Added to HafgufaAlt</li>
      <li> Added to Hagfish</li>
      <li> Added to Hallucigenia (and it's alt form)</li>
      <li> Added to Hippopotamus</li>
      <li> Added to Hogfish</li>
      <li> Added to Leatherback</li>
      <li> Added to Livyatan</li>
      <li> Added to Little Blue</li>
      <li> Added to Little Turtle</li>
      <li> Added to Manta Ray</li>
      <li> Added to Maui Dolphin (and its alt form)</li>
      <li> Added to Minnow</li>
      <li> Added to Moon Jelly</li>
      <li> Added to Moray</li>
      <li> Added to Octopus</li>
      <li> Added to Parrot Fish</li>
      <li> Added to Prawn</li>
      <li> Added to Pufferfish</li>
      <li> Added to Sea Nettle</li>
      <li> Added to Shrimp</li>
      <li> Added to Squidge</li>
      <li> Added to Stonefish</li>
      <li> Added to Strange Turtle</li>
      <li> Added to Te Wheke</li>
      <li> Added to Terribile Pescecane</li>
      <li> Added to Titanic Isopod</li>
      <li> Added to Trapezia</li>
      <li> Added to Urchin</li>
      <li> Added to Vampire Squid</li>
      <li> Added to White Whale</li>
      <li> Added to Yeti Crab</li>
      <li> Added to Great Claw (left and right)</li>
      <li> Added to Frog Crab</li>
      <li> Added to World Turtle (and lil world turtles)</li>
      <li> Added to Isopod</li>
      <li> Added to MoreFish</li>
      <li> Added to BadFish</li>
      <li> Added to GoodFish</li>
      <li> Added to Vodyanoy</li>
    </ul>
    <li>Act 2</li>
      <ul>
        <li>Added to Nokken</li>
        <li>Added to Vodyanitsa</li>
      </ul>
    <ul>
</details>

#### Legends from the Darkness Tribe Changes
If Bundle of Totems is installed together with LFTD, the following tribe adjustments are made:
<details>
<summary>Undead</summary>
  <ul>
    <li>Added to Jiangshi</li>
    <li>Added to Wisp</li>
  </ul>
</details>
<details>
<summary>Aquatic</summary>
  <ul>
    <li>Added to Alligator</li>
    <li>Added to Ahuizotl</li>
    <li>Added to Crab</li>
    <li>Added to Electric Eel</li>
    <li>Added to Giant Lobster</li>
    <li>Added to Nessie</li>
    <li>Added to Penguin</li>
    <li>Added to Dobhar Chu</li>
  </ul>
</details>
If Nevernamed's Bestiary is installed together with LFTD, the following tribe adjustments are made:
<details>
<summary>Crustacean</summary>
  <ul>
    <li>Added to Crab</li>
    <li>Added to Giant Lobster</li>
    <li>Added to Isopod (replaces Insect tribe)</li>
  </ul>
</details>


#### Nevernamed's Sigilarium Tribe Changes
If Bundle of Totems is installed together with Sigilarium, the following tribe adjustments are made:
<details>
<summary>Rodent</summary>
  Without Cross-Compat, using these two mods together results in two different competing Rodent tribes that do not work with one another.  Cross-Compat unifies the two Rodent tribes into a single tribe and migrates all existing rodents to the new tribe.  Only one rodent totem top will exist and only one rodent tribe will show up at kin card events.
</details>
<details>
<summary>Undead</summary>
  <ul>
      <li>Added to Spirit Beast</li>
      <li>Added to Sapphire Skeleton</li>
      <li>Added to Ruby Skeleton</li>
      <li>Added to Emerald Skeleton</li>
      <li>Added to Vagrant Spirit</li>
      <li>Added to Endoskeleton</li>
      <li>Added to Skeletal Beast</li>
      <li>Added to Unnatural Cadaver</li>
      <li>Added to Mycodaver</li>
      <li>Added to Grimora (Act 2)</li>
      <li>Added to Royal (Act 2)</li>
      <li>Added to Dead Hand</li>
  </ul>
</details>

#### Rescribed Tribe Changes
- If Bundle of Totems is installed with Rescribed, the Aquatic tribe is added to Fiddler Crab.
- If Nevernamed's Sigilarium is installed with Rescribed, the Crustacean tribe is added to Fiddler Crab.


#### Side Deck Selector Tribe Changes
- If Bundle of Totems is installed together with Side Deck Selector AND the "Add Rodent Tribe to Squirrels" option is turned on, the Rodent tribe is also added to Tree Squirrels.
- Additionally, the vanilla Squirrel tribe is added to Tree Squirrels

#### Bitty's Challenges Tribe Changes
- If Bundle of Totems is installed together with Bitty's Challenges, the Undead tribe is added to its version of Skeleton Pirate and Skeleton Parrot.

### Card Consolidations and Differentiations
When two or more cards are added that share a name (or have very similar names), those cards will either be renamed to distinguish them from one another or combined into a single new card while preserving as many of the unique aspects of the two.

#### Ahuizotl
Nevernamed's Bestiary and Legends from the Darkness both add the Ahuizotl, a mythical Aztec water-dog.  The two are consolidated into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Ahuizotl| Bestiary| 1 | 2 | ![1 blood](https://i.imgur.com/H6vESv7.png) | Carnivore, Coastguard | Canine | Carnivore: Pay 2 blood to increase power by 3. | 
| Ahuizotl| LFTD | 1 | 2 | ![6 bones](https://i.imgur.com/5EnVPo0.png)| Loose Tail | Canine |  Has special tail with Handy. |
| Ahuizotl | Cross-Compat (Combined) | 1 | 2 | ![1 blood](https://i.imgur.com/H6vESv7.png) ![4 bones](https://i.imgur.com/UvtK0PY.png) | Carnivore, Loose Tail | Canine, Aquatic| Retains LFTD special tail. |

#### Antlion
Nevernamed's Bestiary adds the Antlion and Legends from the Darkness adds both the Antlion Larva (representing the same creature as the Bestiary card) and it's Antlion (representing the more delicate adult flying insect that the larva grows into).  The two concepts are combined, with the Bestiary version becoming the "larva" while preserving the lifecycle aspect of the LFTD card. 

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Antlion| Bestiary| 2 | 3 | ![6 bones](https://i.imgur.com/5EnVPo0.png)| Allure | Insect | Allure: Pulls opposing cards in front of it. |
| Antlion Larva | LFTD | 1 | 1 | ![1 blood](https://i.imgur.com/H6vESv7.png)  | Fledgling (2), Entomophage | Insect | Grows into adult Antlion (renamed "Antlion Lacewing").  <br/>Entomophage: +2 damage to insects |
| Antlion | Cross-Compat (Combined) | 2 | 3 | ![1 blood](https://i.imgur.com/H6vESv7.png) ![4 bones](https://i.imgur.com/UvtK0PY.png) | Allure, Fledgling (2) | Insect | Grows into Antlion Lacewing. |
||
| Antlion (Adult) | LFTD | 0 | 1 | - | Frail Sacrifice, Frozen Away | Insect | Frail Sacrifice: creatures paid for by sacrificing this gain Frail.  <br/>Frozen Away spawns Antlion Larva on death. |
| Antlion Lacewing | Cross-Compat (Combined) | 0 | 1 | - | Airborne, Frail Sacrifice, Frozen Away | Insect | Frozen Away spawns combined Antlion. |

#### Cactus Cat

Nevernamed's Bestiary and Some Felines both add the Cactus Cat, a cryptid / "fearsome critter" resembling a cat covered in cactus spines. The two are consolidated into a single card.
<br/>
Some Feline's version is a nice little defensive card, while Bestiary's is interesting, but difficult to make effective use of.  The combined version of the card should hopefully make it an interesting and effective defensive option.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Cactus Cat | Bestiary | 1 | 5 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Erratic, Surging Quills | - | Erratic: Random movement. <br/>Surging Quills: Escalating thorn damage. |
| Cactus Cat | Some Felines | 1 | 4 | ![1 Blood](https://i.imgur.com/H6vESv7.png) | Sharp Quills, Burrower | Feline |  |
| Cactus Cat | Cross-Compat (Combined) | 1 | 4 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Surging Quills, Burrower | Feline |  |



#### Camazotz

Nevernamed's Bestiary and LFTD both add cards representing Camazotz, a mythical Mayan bat spirit. The two are consolidated into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Camazotz | Bestiary | 2 | 2 | ![2 Blood](https://i.imgur.com/62GUUAC.png) ![3 Bones](https://i.imgur.com/XmTnHld.png) | Swooping Strike, Touch of Death | - | Swooping Strike: Attacks twice, once in the air and then again on the ground. |
| Camazotz | LFTD | Sacrifices this turn | 1 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Airborne | - | Attack increases by 1 for each sacrifice made this turn. |
| Camazotz | Cross-Compat (Combined) | Sacrifices this turn/2 | 2 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Swooping Strike | - | Attack increase is rounded up, so one sac is +1, 3 sacs is +2, etc. |


#### Cheetah

Legends from the Darkness and Some Felines both add Cheetahs, which are consolidated into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Cheetah | LFTD | 2 | 2 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Agile | Feline | Agile: Allows the card to dodge incoming attacks. |
| Cheetah | Some Felines | 2 | 1 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Ambush | Feline | Ambush: Deals 1 damage to the opposing space when played. |
| Cheetah | Cross-Compat (Combined) | 2 | 1 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Agile, Ambush | Feline | Agile movement does not cause Ambush to trigger a second time. |

#### Goose

Nevernamed's Bestiary and Legends from the Darkness both add Goose cards, which are consolidated into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Goose | Bestiary | 2 | 1 | ![1 Blood](https://i.imgur.com/H6vESv7.png) | Annoying | Avian |  |
| Goose | LFTD | 1 | 2 | ![1 Blood](https://i.imgur.com/H6vESv7.png) | Fearsome, Wimpy | Avian | Fearsome: Frightens enemies out of the way of its attacks. <br/>Wimpy: Deals 1 less damage to creatures. |
| Goose | Cross-Compat (Combined) | 2 | 1 | ![1 Blood](https://i.imgur.com/H6vESv7.png) | Fearsome, Wimpy, Annoying | Avian | |

#### King Cobra

Nevernamed's Bestiary and LFTD both add King Cobra cards, which are combined into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| King Cobra | Bestiary | 3 | 5 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Commander | Reptile | Commander: Adjacent creatures retaliate against attackers. |
| King Cobra | LFTD | 1 | 2 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Toxin (Sickening) | Reptile | Toxin (Sickening): Struck creatures gradually lose attack. |
| King Cobra | Cross-Compat (Combined) | 3 | 4 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Commander, Toxin (Sickening) | Reptile | |

#### Lion

Bestiary, LFTD, and Some Felines all add different Lion cards. The Bestiary and Some Felines versions are consolidated, while the LFTD version is differentiated.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Lion | Bestiary | 4 | 5 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Trophy Hunter | - | Trophy Hunter: Always attacks the strongest opposing creature. |
| Lion | Some Felines | 4 | 4 | ![6 Bones](https://i.imgur.com/5EnVPo0.png) | Pride | Feline | Pride: Increases the health of adjacent creatures. |
| Pridelord (Renamed) | LFTD | 2 | 4 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Tribe Attack, Tribe Health | Feline | Renamed from Lion. Remains a separate card; buffs the stats of its tribe. |
| Lion | Cross-Compat (Combined) | 4 | 5 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) ![2 Bones](https://i.imgur.com/beJhD7d.png) | Pride, Trophy Hunter | Feline | The Some Felines Lion Cub evolves into this creature. |

#### Mongoose

Bestiary and LFTD both add Mongoose cards, which are consolidated into a single creature.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Mongoose | Bestiary | 2 | 2 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Snakebite | - | Snakebite: Deals +2 damage to Reptiles. |
| Mongoose | LFTD | 1 | 3 | ![4 Bones](https://i.imgur.com/UvtK0PY.png) | Made of Stone | - |  |
| Mongoose | Cross-Compat (Combined) | 1 | 3 | ![4 Bones](https://i.imgur.com/UvtK0PY.png) | Made of Stone, Snakebite | - |  |

#### Tiger

Both LFTD and Some Felines add Tigers. These are consolidated into a single card.

| Name | Source Mod | Power | Health | Cost | Sigils | Tribes | Notes |
|:--|:--|--:|--:|:--|:--|:--|:--|
| Tiger | LFTD | 4 | 4 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Bully | Feline | Bully: Always attacks the weakest opposing creature. |
| Tiger | Some Felines | 2 | 4 | ![2 Blood](https://i.imgur.com/62GUUAC.png) | Brazen | Feline | Brazen: Gains attack when reduced to half health. |
| Tiger | Cross-Compat (Combined) | 4 | 4 | ![3 Blood](https://i.imgur.com/Ckvc6Ww.png) | Bully, Brazen | Feline | 
#### Non-consolidation name changes
- If multiple Camels are present, the Bestiary Camel is renamed to "Dromedary" and the LFTD Camel is renamed to "Bactrian Camel".
- If multiple Chupacabras are present, the LFTD version will be renamed to "Barghest"
- If multiple Chickens are present, the Bestiary Chicken and Chicken Swarm are renamed to "Cucco" and "Cucco Swarm" and the LFTD Chicken is renamed to "Rooster"
- The LFTD Automaton is renamed to "Rusted Construct" to differentiate it from the vanilla Automaton card.
- If the Some Felines "Fishing Cat" is present, the "Fisher Cat" from LFTD is renamed to "Fisher" and its Feline tribe is removed (Fishers/Fisher Cats are actually a type of weasel/marten).
- If multiple similar Crabs exist, the LFTD Crab is renamed to "Shore Crab" and the Bestiary Crab is renamed to "Rock Crab".
- If multiple Leopard cards are present, the LFTD Leopard is renamed to "Panther"
- If multiple Lynx cards exist, the LFTD Lynx us renamed to "Catamount".
- If both the LFTD Skinwalker (representing the traditional evil shapeshifting shaman) and the Bestiary Skinwalker (representing literal skins that walk) exist, the latter is renamed to "Patchwork".

## Configuration

Cross-Compat has no configuration of its own, but respects Bundle of Totems' "Add Rodent Tribe To Squirrels" setting. If enabled, Cross-Compat will additionally add Bundle of Totems' Rodent tribe to Tree Squirrel from Side Deck Selector.


## Bug Reports

Feel free to report any issues on the [tracker](https://github.com/addie-cat/InscryptionCrossCompat/issues).

(Please include your mod list and relevant BepInEx logs if possible!)

