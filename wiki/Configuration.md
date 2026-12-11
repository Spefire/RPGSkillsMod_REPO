# Configuration

All settings are stored in the BepInEx config file for the mod
(`BepInEx/config/com.spefire.rpgskillsmod.cfg`), generated the first time
you launch the game with the mod installed.

## General

| Setting | Default | Description |
|---|---|---|
| `EnableMod` | `true` | Enable or disable the mod entirely. |
| `DebugMode` | `false` | Sets every skill cooldown to 20s and allows changing class inside levels. Requires a game restart. |

## Controls

| Setting | Default | Description |
|---|---|---|
| `PreviousClassKey` | `F6` | Key used to select the previous class. |
| `NextClassKey` | `F8` | Key used to select the next class. |
| `SkillKey` | `F` | Key used to activate the primary skill. |
| `SkillKey2` | `R` | Key used to activate the secondary skill. |
| `ToggleSkillUIKey` | `H` | Key used to show or hide the skill UI. |

Any of these can be changed to any `KeyCode` value by editing the config
file, or through a config manager mod (e.g. BepInEx Configuration Manager)
in-game.

## Skills

Skill values (cooldowns, durations, radii...) are fixed and can't be
configured, so balance changes always apply to everyone. They are listed on
each [class page](https://github.com/Spefire/RPGSkillsMod_REPO/blob/master/wiki/Classes-and-Skills.md).
