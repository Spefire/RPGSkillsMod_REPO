# Changelog

All notable changes to this project will be documented in this file.

The format is based on **Keep a Changelog**, and this project follows **Semantic Versioning**.

---

## [3.2.0] - Fixed skill values, Mini Runner & fixes

### Changed
* Skill settings (`Cooldown`, `Duration`, `Radius`, `SizeMultiplier`...) are no longer configurable: values are fixed in the code so balance changes reach everyone. Controls and `EnableMod` stay configurable.
* New `DebugMode` setting (off by default): 20s cooldowns and class change allowed inside levels.
* *Mini Runner*: size is now x0.33 (was x0.25), and the sprint speed bonus (+3) becomes a minimum: your speed level is raised to 4 if lower, never reduced.
* *Berserk*: the strength bonus (+20) becomes a minimum: grab and throw strength are raised to level 12 if lower, never reduced.
* *Doom*: cooldown is now 60s (was 180s). Only the game's native vortex pulls now, and `Radius` is removed.
* *Raise Dead*: the revived player is invincible for 5s (needs the mod on their side in multiplayer).
* *Divine Taunt*: on activation, all enemies now target you, including those without vision or already chasing.
* *Reload* is replaced by **Unlimited Charges**: items you hold use no battery for 15s (cooldown 60s). The host must have the mod in multiplayer.
* *Phantom*: enemies currently seeing or chasing you lose you on activation.

### Fixed
* *Berserk*: the strength bonus now works for clients (it only applied locally before).
* *Shockwave* now actually repels enemies: the push is applied to their real physics body, away from you.
* *Transmutation*: health cost and the copy's value now use the valuable's current (damaged) value instead of its original one.

---

## [3.1.1] - Balance tweaks

### Changed
* *Shockwave*: stun duration is now 5s (was 10s).
* *Doom*: duration is now 5s (was 15s).
* *Teleportation*: beacon `Radius` is now 1m (was 1.5m).
* *Berserk*: cooldown is now 60s (was 30s).
* *Nature's Blessing*: health pool is now 40 (was 50).
* *Rikiki*: cooldown is now 60s (was 180s).
* *Reload* recharges 2 battery bars (was 1), configurable with `Bars`.

---

## [3.1.0] - Witch, Berserk, Shockwave & Soldier tweaks

### Added
* New **Witch** class: *Rikiki* (halves the size of the held valuable, once per item) and *Doom* (launches a vortex that pulls everything in).

### Changed
* *Berserk* disables grab overcharge while active.
* *Shockwave*: 10s stun by default, twice the push force.
* Soldier skills swapped: *Kaboum* is now primary, *Reload* secondary.
* *Teleportation* now places **two linked beacons** (3 presses: first, second, remove); every player with the mod who steps on one is teleported to the other. New `Radius` setting (1.5). Cooldown is now 180s after removing the beacons.

---

## [3.0.0] - Skills rebalance

### Changed
* *Best Runner* is now **Mini Runner**: also shrinks you (`SizeMultiplier`, 0.25) and adds sprint speed (`SpeedLevels`, 3).
* *Duplicate* is now **Transmutation**: costs health (1 per $500 of value).
* *Kaboum* (formerly KABOUM): 3 grenades by default, explode on impact.
* *Berserk* also enlarges you (`SizeMultiplier`, 1.5).
* *Transmutation* can kill you if it costs exactly all your health.
* Failed skills now log a warning in the console with the reason.
* *Reload* recharges one battery bar per use.
* *Raise Dead* no longer costs health.
* *Treasure Sense* reveals valuables in your room.
* *Predator Sense* and *Divine Taunt* now cover the whole map.
* *Predator Sense* and *Divine Taunt* last 15s, *Nature's Blessing* radius is 10m.
* Cooldowns: 30s for *Berserk*, *Treasure Sense*, *Teleportation*, *Reload*, *Nature's Blessing*; 60s for *Predator Sense*, *Divine Taunt*, *Shockwave*, *Mini Runner*, *Phantom*, *Reinforce*, *Kaboum*; 180s for *Raise Dead*, *Transmutation*.
* `Radius` and `HealthSacrifice` settings removed. Config sections are now named after the skill (e.g. `Scout` → `MiniRunner`, `Duplicate` → `Transmutation`); previous values are reset.

### Fixed
* *Raise Dead*: the green cast effect no longer stays on after reviving yourself.
* *Phantom*'s wings now show for the whole duration, not only while tumbling.

### Removed
* The Enchanter's *Minimoys* skill, merged into *Mini Runner*.

### Added
* **French translation** of skill names, descriptions and HUD, when the game is set to French.
* Enchanter skill **Teleportation**: place a beacon, then teleport back to it (`PlaceCooldown`, 5s).
* *Phantom* grants **tumble wings** (`WingsLevel`, 10): fly freely while tumbling, with an unlimited gauge.
* *Predator Sense* also marks **players in blue** for every player.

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
