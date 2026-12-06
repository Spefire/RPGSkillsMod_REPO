# Changelog

All notable changes to this project will be documented in this file.

The format is based on **Keep a Changelog**, and this project follows **Semantic Versioning**.

---

## [Unreleased]

### Changed
* *Best Runner* (Scout) is now **Mini Runner**: on top of infinite stamina it shrinks you to a quarter of your size (`SizeMultiplier`, default 0.25) and adds sprint speed levels like the shop upgrade (`SpeedLevels`, default 4). Both settings now live in the `MiniRunner` config section.
* *Kaboum* (formerly KABOUM) now throws 3 grenades by default.
* *Duplicate* is now **Transmutation**: it costs health (1 per $500 of value, min 5, max 75; `DollarsPerHealth`, `MinHealthCost`, `MaxHealthCost`). Config section `Duplicate` → `Transmutation`.
* *Reload* now recharges a single battery bar per use.
* *Raise Dead* no longer costs health (`HealthSacrifice` removed).
* *Treasure Sense* now reveals the valuables in your room instead of using a radius (`Radius` removed).
* *Divine Taunt* now taunts every enemy on the map (`Radius` removed).
* *Kaboum* grenades now explode on impact (the fuse remains as a fallback).
* *Predator Sense* now marks every enemy on the map, with no radius limit. Its `Radius` setting is removed.
* Cooldowns rebalanced: 30s for *Berserk*, *Treasure Sense*, *Teleportation*, *Reload*, *Nature's Blessing*; 60s for *Predator Sense*, *Divine Taunt*, *Shockwave*, *Mini Runner*, *Phantom*, *Reinforce*, *Kaboum*; 180s for *Raise Dead*, *Transmutation*; every duration is now 15s (*Predator Sense*, *Divine Taunt*) and every radius 10m (*Nature's Blessing*).
* Config sections are now named after the skill, not the class (e.g. `Scout` → `MiniRunner`, `Grenadier` → `Kaboum`). Previous values are reset to defaults.

### Fixed
* *Raise Dead*: the Druid's green cast effect no longer stays on forever after reviving yourself.
* *Phantom*'s wings are now displayed for the whole duration instead of only while tumbling.

### Removed
* The Enchanter's *Minimoys* skill, merged into the Scout's *Mini Runner*. Its `Minimoys` config section is no longer used.

### Added
* New Enchanter skill **Teleportation**: the same key places a beacon, then teleports you back to it (visible to every player with the mod, removed at the end of the level). New `Teleportation` config section (`Cooldown` 60, `PlaceCooldown` 5).
* *Phantom* now also grants **tumble wings** for its duration: while tumbling you can fly freely, with an unlimited wing gauge. Visible to every player. New `Phantom` > `WingsLevel` config (default 10).
* *Predator Sense* now also marks **players in blue** on the map for every player, alongside the red enemy markers (each player sees their teammates, at any distance).

---

## [2.1.0] - Enchanter & Soldier

### Fixed

* The class and skill HUD now hides while the map is open, during the moon announcement, and whenever the game hides its own HUD, instead of overlapping with them.
* *Nature's Blessing* now heals allies when the Druid is not the host (the game rejects heal RPCs from non-host players, so the host relays them). Refused, without using the cooldown, if the host doesn't have the mod.

### Added

* New **Enchanter** class: *Duplicate* (copies the held valuable) and *Minimoys* (shrinks you to a quarter of your size and doubles your speed).
* New **Soldier** class: *Reload* (fully recharges the held item) and *Kaboum* (launches a volley of explosive grenades in front of you).
* Cooldowns, durations, radii, and a few amounts (Druid heal, Necromancer sacrifice, Warrior strength levels) are now configurable per skill in the `.cfg` file. Defaults are unchanged. A game restart is required to apply changes.

---

## [2.0.0] - Robustness pass

### Added

* Clients now keep their chosen class in a local save file, so joining a game no longer resets it.
* Skills needing the host are refused (cooldown not consumed) with a console warning if the host doesn't have the mod.

### Changed

* **Breaking:** the secondary skill key now defaults to `R` instead of `G` (existing configs keep their value).
* The class HUD shows "No class" and hides the help icon when no class is selected.

### Removed

* Removed the Konami code easter egg.

### Fixed

* Fixed *Berserk* and *Best Runner* staying active (and *Berserk*'s bonus being saved) after a level end, class change or save.
* Fixed hotkeys triggering while typing in the chat.
* Fixed *Raise Dead* costing health when the host couldn't relay the revival.
* Fixed a memory leak on stored death positions.

---

## [1.1.0] - Multiplayer reliability pass

### Added

* Added a **Toggle Skill UI** key (`H` by default, configurable via `ToggleSkillUIKey`) to show or hide the skill HUD (name, description, properties, cooldown) on demand, for players who find it too intrusive.
* Added a hidden Konami code easter egg (`↑ ↑ ↓ ↓ ← → ← → B A`) that toggles free in-run class changes for everyone, synced across all players.

### Fixed

* Fixed several skills silently doing nothing when used by a non-host player in multiplayer, since the underlying game calls they relied on only take effect when triggered by the master client: Mage's *Phantom* invisibility, *Reinforce* indestructibility, Paladin's *Divine Taunt* enemy targeting, and *Shockwave* stun/knockback are now relayed to the host so they work for every player.
* Fixed Druid's self-revive (*Raise Dead*) sometimes reviving the player high up near the truck instead of at their actual death location.
* Fixed the host occasionally losing their saved class when loading a multiplayer save; class data now lives in its own save file instead of sharing one the game frequently rewrites (existing saves are migrated automatically).

---

## [0.6.0] - Reconsolidation: 2 skills per class

### Changed

* Consolidated the 10 classes down to **5**, each now wielding **2 independent active skills** instead of one:
  * **Warrior**: *Berserk* + *Predator Sense* (merged from Ranger)
  * **Paladin**: *Divine Taunt* + *Shockwave* (merged from Monk)
  * **Scout**: *Best Runner* + *Treasure Sense* (merged from Treasure Hunter)
  * **Druid**: *Nature's Blessing* + *Raise Dead* (merged from Necromancer)
  * **Mage**: *Phantom* (merged from Assassin) + *Reinforce* (merged from Blacksmith)
* Each skill now has its own independent cooldown, tracked and displayed separately.
* Updated the in-game HUD to show both skills (name, description, properties, cooldown, key hint) for the selected class.
* Updated the README's Classes & Skills table for the new 5-class/2-skill layout.

### Added

* Added a secondary skill key (**G** by default, configurable) to activate each class's second skill, alongside the existing primary skill key (**F**).

---

## [0.5.0] - Visual feedback & some skills rework

### Added

* Added a visual/light cast effect that plays on the caster whenever a skill is used, colored per class.

### Changed

* Renamed the Assassin's *Shadow Step* to **Phantom**, and added a floating (zero-gravity) effect on top of the existing invisibility.
* Reworked the Necromancer's *Raise Dead*: reviving an ally now requires physically holding their severed head, instead of an unreliable nearby-ally radius check that rarely worked.

### Fixed

* Fixed an exception in the skill cast effect potentially aborting skill activation before the cooldown was applied.
* Fixed the Druid's skill and description.

### Known Issues

* Assassin's *Phantom* only prevents **new** enemy detections; it doesn't un-taunt enemies that are already chasing the caster when the skill is used.

---

## [0.4.0] - Reliability pass

### Changed

* Reworked the Paladin's *Divine Shield* into **Divine Taunt**: still grants temporary invulnerability, but now also forces nearby enemies to focus the caster.
* Reworked the Warrior's *Berserk* to use the same permanent strength/throw upgrade mechanism as the in-game shop items, instead of a temporary stat override that didn't always stick.
* Added a status column (✅ OK / 🧪 Testing / ❌ Broken) to the class/skill table in the README for testing transparency.

### Fixed

* Fixed the Scout's *Best Runner* hardcoding energy to 100 instead of the player's real max, which caused an incorrect HUD readout and leftover excess stamina after the skill ended.

### Known Issues

* Assassin's *Shadow Step* only prevents new enemy detections; it doesn't un-taunt enemies that are already chasing the caster when the skill is used.

---

## [0.3.0] - Active skills release

### Added

* Implemented active skills for every class (previously just a framework with no effect).
* Added the **Paladin** class (*Divine Shield*: temporary invulnerability to all damage).
* Added the **Treasure Hunter** class (*Treasure Sense*: reveals nearby valuables).
* Added the **Blacksmith** class, replacing Alchemist (*Reinforce*: makes the held item unbreakable).
* Skill activation is now announced in the in-game chat.

### Fixed

* Fixed skills' `Execute`/`Update` logic not running for some classes (e.g. Warrior).

---

## [0.2.0] - Config and UI improvements

### Added

* Added a configuration file using BepInEx.
* Added configurable keybinds
* Added an option to enable or disable the mod.
* Added support for future configuration options.

### Changed

* Reworked the skill UI.
* The skill activation key is now displayed when the skill is ready.

### Fixed

* Fixed several UI initialization issues.
* Improved UI stability and cleanup.

---

## [0.1.0] - Initial Preview

### Added

* Added the class system.
* Added 8 selectable classes:

  * Necromancer
  * Druid
  * Warrior
  * Assassin
  * Scout
  * Guardian
  * Alchemist
  * None
* Added class selection UI in the Shop and Lobby.
* Added an in-game class HUD.
* Added class persistence through the game's save system.
* Added the framework for active class skills.
* Added cooldown infrastructure for future skills.

### Notes

* Active skills are **not implemented yet**.
* This is an early preview release intended for testing and feedback.
* Existing saves should remain compatible with future updates.
