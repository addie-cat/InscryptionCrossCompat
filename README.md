# Inscryption Cross-Compat

Inscryption Cross-Compat provides compatibility fixes and content adjustments across several other Inscryption mods. 
It helps keep card registrations, tribe memberships, and ability display names consistent when multiple mods are installed together.
This mod is intended for play in KCM, but should work just fine though all acts.  Has not been tested with P03 in KCM or GrimoraMod, but shouldn't break anything.

## Features

- **Card consolidations:** Resolves known duplicate or overlapping card registrations. Cards with the same name or that represent the same creature are either differentiated from one another or consolidated into a single card, preserving as many of the unique features of each as possible.
- **Tribe adjustments:** Updates tribe memberships to improve compatibility between modded cards and tribes.
- **Sigil display names:** Renames sigils that share names between mods in order to differentiate them.
- **Conditional compatibility:** All supported mod integrations are optional - changes are only applied when the relevant mods and card registrations are available.

## Requirements

- Inscryption
- BepInEx
- [InscryptionAPI](https://thunderstore.io/c/inscryption/p/API_dev/API/)

InscryptionAPI is a required dependency and will be installed automatically by supported mod managers.

## Supported Integrations

The following mods provide optional content that Cross-Compat can recognize and modify:

- **[Nevernamed's Bestiary](https://thunderstore.io/c/inscryption/p/Nevernamed/Nevernameds_Bestiary/)**
	- Consolidates overlapping creature registrations with Legends From the Darkness and Some Felines.
		- 7 cards have potential consolidations
	- Adds Bestiary cards to Bundle of Totems' Feline, Aquatic, and Undead tribes, as well as a few additions to Sigilarium's Crustacean tribe.
		- Tribe adjustments are made for 10 Felines, 66 Undead, 3 Crustaceans, and 76 Aquatic cards. (Note that these include some cards unique to Act 2)
	- Renames some cards to distinguish overlapping identities.
		- 5 cards have potential name updates

- **[Nevernamed's Sigilarium](https://thunderstore.io/c/inscryption/p/Nevernamed/Nevernameds_Sigilarium/)**
	- Provides the Crustacean tribe to compatible Legends From the Darkness and ReScribed cards.
	- When Bundle of Totems is installed, unifies their separate Rodent tribes into a single functional tribe.
		- 27 rodents can have their tribe unified

- **[Legends From the Darkness](https://thunderstore.io/c/inscryption/p/Inscryption_LFTD/Legends_From_The_Darkness/)**
	- Consolidates overlapping creature registrations with Nevernamed's Bestiary and Some Felines.
		- 7 cards have potential consolidations
	- Adds cards to Sigilarium's Crustacean tribe and Bundle of Totems' Aquatic and Undead tribes.
		- Tribe memberships are added for 2 Undead, 3 Crustaceans, and 8 Aquatic cards.
	- Renames certain cards to distinguish overlapping identities.
		- 10 cards have potential name updates

- **[Some Felines](https://thunderstore.io/c/inscryption/p/liirects/Some_Felines/)**
	- Consolidates overlapping creature registrations with Nevernamed's Bestiary and Legends from the Darkness
		- 4 cards have potential consolidations

- **[Bundle of Totems](https://thunderstore.io/c/inscryption/p/Lily/Bundle_Of_Totems/)**
	- Provides the Feline, Aquatic, Undead, and Rodent tribes to additional creatures from other mods.
	- When installed alongside Sigilarium, the Rodent tribes from each are unified into a single tribe.
	- If "Add Rodent Tribe To Squirrels" is enabled, also add that tribe to Side Deck Selector's Tree Squirrel.

- **[ReScribed](https://thunderstore.io/c/inscryption/p/Team_ReBaloed/ReScribed/)**
	- Adds 1 card (Fiddler Crab) to Sigilarium's Crustacean tribe and Bundle of Totems' Aquatic tribe.

- **[Side Deck Selector](https://thunderstore.io/c/inscryption/p/Infiniscryption/Side_Deck_Selector/)**
	- Adds the vanilla Squirrel tribe to Tree Squirrel.
	- When Bundle of Totems' "Add Rodent Tribe To Squirrels" setting is enabled, also adds its Rodent tribe.

- **[Bitty's Challenges](https://thunderstore.io/c/inscryption/p/bitty45/BittysChallenges/)**
	- Adds 2 cards (Skeleton Parrot and Skeleton Pirate) to Bundle of Totems' Undead tribe.

- **[Region Expansions](https://thunderstore.io/c/inscryption/p/Void_Slime/Region_Expansions/)**
	- Makes one small adjustment, removing the Crustacean tribe from Rock Mussel.

- **[All The Sigils](https://thunderstore.io/c/inscryption/p/AllTheSigils/All_The_Sigils/)**
	- Renames 2 sigils that have overlapping names with Nevernamed's Sigilarium (Giant -> Lunker and Burning -> Burning Spirit)

## Configuration

Cross-Compat has no configuration of its own, but respects Bundle of Totems' "Add Rodent Tribe To Squirrels" setting. If enabled, Cross-Compat will additionally add Bundle of Totems' Rodent tribe to Tree Squirrel from Side Deck Selector.


## Bug Reports

Feel free to report any issues on the [tracker](https://github.com/addie-cat/InscryptionCrossCompat/issues).

(Please include your mod list and relevant BepInEx logs if possible!)
