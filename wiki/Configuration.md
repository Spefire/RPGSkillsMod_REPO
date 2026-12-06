# Configuration

All settings are stored in the BepInEx config file for the mod
(`BepInEx/config/com.spefire.rpgskillsmod.cfg`), generated the first time
you launch the game with the mod installed.

## General

| Setting | Default | Description |
|---|---|---|
| `EnableMod` | `true` | Enable or disable the mod entirely. |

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

Each skill has its own section (named after the skill) in the config file.
Changes require a game restart. In multiplayer, the values used are those of
the player casting the skill.

| Section | Settings (default) |
|---|---|
| `DivineTaunt` | `Cooldown` (60), `Duration` (15) |
| `NaturesBlessing` | `Cooldown` (30), `Radius` (10), `Health` (50) |
| `MiniRunner` | `Cooldown` (60), `Duration` (15), `SpeedLevels` (4), `SizeMultiplier` (0.25) |
| `Shockwave` | `Cooldown` (60), `Radius` (10), `Duration` (5, stun) |
| `Reinforce` | `Cooldown` (60) |
| `Phantom` | `Cooldown` (60), `Duration` (15), `WingsLevel` (10) |
| `RaiseDead` | `Cooldown` (180) |
| `PredatorSense` | `Cooldown` (60), `Duration` (15) | |
| `Berserk` | `Cooldown` (30), `Duration` (15), `StrengthLevels` (20) |
| `TreasureSense` | `Cooldown` (30) |
| `Transmutation` | `Cooldown` (180), `DollarsPerHealth` (500), `MinHealthCost` (5), `MaxHealthCost` (75) |
| `Teleportation` | `Cooldown` (30, after teleporting), `PlaceCooldown` (5, after placing the beacon) |
| `Reload` | `Cooldown` (30) |
| `Kaboum` | `Cooldown` (60), `Grenades` (3) |

Cooldowns and durations are in seconds, radii in meters.
