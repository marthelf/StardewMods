# Useful Hats

A [Stardew Valley](https://www.stardewvalley.net/) mod that makes every hat in the game actually do something. Available on [Nexus](https://www.nexusmods.com/stardewvalley/mods/49384). Each of the 121 obtainable vanilla hats gives a small themed stat buff while worn. The Fishing Hat helps you fish, the Hard Hat protects you in the mines, and the Leprechaun Hat makes you lucky. The rarer the hat, the stronger the buff.

Buffs appear as a normal buff icon while the hat is worn and vanish the moment you take it off. Every hat's tooltip lists its stats, so you always know what you're putting on.

And on Spirit's Eve, wearing a costume gets you noticed.

## Requirements

- Stardew Valley 1.6+
- [SMAPI](https://smapi.io/) 4.0 or newer

No other mods required. [Stardew Valley Expanded](https://www.nexusmods.com/stardewvalley/mods/3753) is supported if you have it.

## Installation

1. Install [SMAPI](https://smapi.io/).
2. Download the latest release and unzip it into your `Stardew Valley/Mods` folder.
3. Launch the game through SMAPI. Put on a hat!

To uninstall, delete the `UsefulHats` folder from `Mods`.

## How it works

While you wear a hat that has stats defined, the mod keeps a single buff active whose effects match that hat. Swap hats and the buff swaps with you; take the hat off and it's gone. Buff stats can include Farming, Fishing, Mining, Foraging, Luck, Attack, Defense, Immunity, Speed, Max Stamina, and Magnetic Radius.

Balance follows a simple rarity budget: common shop and tailoring hats give about one point of value, achievement hats two, rare drops three, and the near-impossible endgame hats are deliberately strong. A handful of legendary hats (you'll know them when you find them) break the rules on purpose.

## Halloween costumes

43 of the game's hats count as costumes. Masks, animal ears, helmets, pirate hats, and anything else that makes you look like something you aren't. Their tooltips say so on Fall 27.

Wear one on Spirit's Eve and the first villager conversation of the day earns you friendship points, with a larger bonus for the children. Most villagers have something to say about it, too. Put the costume on before you leave the farm. Anyone you've already spoken to that morning has had their conversation and won't count.

Villager comments are suppressed during the Spirit's Eve festival itself so they don't interrupt the maze, but friendship still accrues.

> **Note on saves:** unlike the stat buffs, friendship points are permanent and written to your save. Everything else the mod does is temporary, but the Halloween bonus is not something uninstalling will undo. If you'd rather it never happened, set `EnableHalloweenCostumes` to `false` in `config.json`.

## Configuration

Everything lives in `config.json` (generated next to the mod's DLL on first launch).

### Hat stats

Each entry under `Hats` maps a hat ID to its stats:

```json
"5": {
      "Farming": 0,
      "Fishing": 1,
      "Mining": 0,
      "Foraging": 0,
      "Luck": 0,
      "Attack": 0,
      "Defense": 0,
      "Speed": 0,
      "MaxStamina": 0,
      "MagneticRadius": 0,
      "Immunity": 0
    },
```

Any stat you omit defaults to 0. Change any value, add or remove hats, and restart the game to apply.

**Custom hats from other mods work too:** add an entry with the custom hat's ID and it gets a buff like any other. To find a hat's ID, wear it in-game and press `F5`. The ID is logged to the SMAPI console.

Note: `MaxStamina` is in raw energy points (20–40 is noticeable) and `MagneticRadius` is in pixels (one tile = 64). The other stats use small numbers like +1 or +2.

### Halloween settings

| Setting | Default | What it does |
| --- | --- | --- |
| `EnableHalloweenCostumes` | `true` | Master switch. Set to `false` and the whole Halloween feature is off. No friendship, no comments, no tooltip line. The stat buffs are unaffected. |
| `EnableCostumeDialogue` | `true` | Set to `false` to keep the friendship bonus but stop villagers commenting. |
| `CostumeHats` | 43 hat IDs | Which hats count as costumes. Uses the same IDs as `Hats`, so `F5` works here too. |
| `CostumeKids` | Vincent, Jas, Leo, Morgan | Villagers who give the larger bonus. Use internal names. |
| `CostumeFriendshipPoints` | 25 | Points per villager. 250 is a full heart. |
| `CostumeKidFriendshipPoints` | 50 | Points for anyone listed in `CostumeKids`. |

Want the flavour without the balance change? Leave everything enabled and set both point values to `0`. You keep the comments and the tooltip, but no friendship is written to your save.

## Translations and custom dialogue

All text the mod shows you lives in `i18n/default.json`, including 49 villager costume comments covering the vanilla cast and Stardew Valley Expanded.

Villager lines are keyed by internal name:

```json
"costume.dialogue.Abigail": "Whoa, that's actually really cool. I love it."
```

Edit any line to taste, or add a key for a villager from another mod. Anyone without a line, or with an empty one, falls back to `costume.dialogue.default`, so you can rewrite them at your own pace without breaking anything.

Translations are welcome: copy `default.json` to `de.json`, `fr.json`, or any [supported locale code](https://stardewvalleywiki.com/Modding:Translations) and translate the values.

## Building from source

The mod is a standard SMAPI C# project. Clone the repo, open the folder in your IDE, and run `dotnet build`. [ModBuildConfig](https://www.nuget.org/packages/Pathoschild.Stardew.ModBuildConfig) finds your game install and deploys the mod automatically. A release zip is generated under `bin/Release` when building with `-c Release`.

## Changelog

### 1.2.0

- Costume hats now earn friendship on Spirit's Eve (Fall 27), with a larger bonus for the children.
- Villagers comment on your costume. 49 written lines covering the vanilla cast and Stardew Valley Expanded. Comments are suppressed during the festival itself.
- Costume hats show a "Halloween Costume!" line in their tooltip on Fall 27 only.
- The whole Halloween feature can be switched off with `EnableHalloweenCostumes`, or the villager comments alone with `EnableCostumeDialogue`.
- New config options: `CostumeHats`, `CostumeKids`, `CostumeFriendshipPoints`, `CostumeKidFriendshipPoints`. These are added to an existing `config.json` automatically, so your hat balance is preserved on update.
- All user-facing text moved to `i18n/default.json` and is now translatable.
- Fixed: the Leprechaun Hat's config key now matches the vanilla hat ID (`LeprechuanHat`).

### 1.1.0

- Hat tooltips now list the hat's stats in the description, one per line.
- Tooltip text is generated from your `config.json`, so custom balance and custom hats are reflected automatically.

### 1.0.0

- Initial release. Themed, rarity-scaled stat buffs for all 121 obtainable vanilla hats, fully configurable, with custom hat support.

## Credits

- **ConcernedApe** for Stardew Valley
- **Pathoschild** for SMAPI and the mod build tooling
- The [Stardew Valley Wiki](https://stardewvalleywiki.com/) modding docs and hat list
- The [Stardew Valley Expanded Wiki](https://stardewvalleyexpanded.wiki.gg/) for its villager list
