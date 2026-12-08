# Forsaken Power Wheel

You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.

And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.

Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.

Select your powers at the stones once, then press your configured key (**F8** by default) to open a power wheel wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.

Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.

## What it does

Claim a power at the sacrificial stones once, then select it anywhere through the wheel. Unlocks are saved with your character separately for each world. Picking up or mounting a trophy does not unlock its power: the selection at the stone must finish. Newly claimed powers appear even if the wheel is already open, and removing a trophy does not remove its unlock.

Press **F8** to open the wheel and click an available power to select it. Press F8 again, press Escape, or click the center to cancel. Hovering previews a power in the center; moving back to the center shows your current power. Locked sectors remain empty. The seven powers keep their progression order clockwise from the upper right, with Moder at the bottom.

Switching plays the normal stone-selection effects and changes your power after the game's delay. It does not activate the ability or reset its cooldown; use the game's usual control to activate it. Selecting your current power simply closes the wheel.

Entering another world keeps your selected power, including its center preview, but only powers claimed in that world can be selected from the wheel. You can open an empty wheel before claiming your first power there without losing the power you brought with you.

The wheel does not pause the game. It works in the inventory and build menu, including while movement keys are held. It stays closed in the pause menu or console and while typing, including in the build-menu search field. A visible search field alone does not block it.

## Configuration

After the first launch, edit `BepInEx/config/zortnag.forsakenpowerwheel.cfg`:

```ini
[Controls]
CycleKey = F8

[Appearance]
IconPack = Rendered
```

Save your changes, then run `forsakenpowerwheel reload` in the game console to apply them without leaving the world. Restarting the game also loads the changes.

Set `IconPack` to `Rendered` for trophy model images or `Original` for the game's standard trophy icons.

## Installation

- **Manual installation.** Install BepInEx 5 for Valheim, create a `ForsakenPowerWheel` folder under `BepInEx/plugins`, and copy `ForsakenPowerWheel.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.

Only the client needs the mod.

After installing the mod, visit the sacrificial stones and select each power you want to cycle through, even if you have used it before.

See [the manual test plan](TESTING.md) for current regression checks.
