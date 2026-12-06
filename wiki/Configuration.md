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
| `DivineTaunt` | `Cooldown` (60), `Duration` (10), `Radius` (15) |
| `NaturesBlessing` | `Cooldown` (45), `Radius` (5), `Health` (50) |
| `MiniRunner` | `Cooldown` (60), `Duration` (15), `SpeedLevels` (4), `SizeMultiplier` (0.25) |
| `Shockwave` | `Cooldown` (75), `Radius` (10), `Duration` (5, stun) |
| `Reinforce` | `Cooldown` (90) |
| `Phantom` | `Cooldown` (60), `Duration` (15), `WingsLevel` (10) |
| `RaiseDead` | `Cooldown` (120), `HealthSacrifice` (25) |
| `PredatorSense` | `Cooldown` (60), `Radius` (30), `Duration` (20) |
| `Berserk` | `Cooldown` (90), `Duration` (15), `StrengthLevels` (20) |
| `TreasureSense` | `Cooldown` (60), `Radius` (15) |
| `Duplicate` | `Cooldown` (180) |
| `Teleportation` | `Cooldown` (60, after teleporting), `PlaceCooldown` (5, after placing the beacon) |
| `Reload` | `Cooldown` (45) |
| `Kaboum` | `Cooldown` (90), `Grenades` (3) |

Cooldowns and durations are in seconds, radii in meters.
