# Forsaken Power Wheel

You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.

And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.

Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.

Select your powers at the stones once, then press your configured key (**F8** by default) to open a power wheel wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.

Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.

## What it does

Press **F8** (configurable) to open a wheel and choose between Forsaken powers you have claimed at the sacrificial stones in the current world.

To claim a power, select it at its stone and wait for the selection to finish.

Your selected power stays with you when you enter another world. Powers available in the wheel are remembered separately for each character in each world.

Choose between two icon styles: the game's original trophy icons or rendered trophy models.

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

## Compatibility

Forsaken Power Wheel is a client-side mod: install it on your client only. No server installation is required, and other players do not need the mod.

## Installation

- **Manual installation.** Install BepInEx 5 for Valheim, create a `ForsakenPowerWheel` folder under `BepInEx/plugins`, and copy `ForsakenPowerWheel.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.


After installing the mod, visit the sacrificial stones and select each power you want to cycle through, even if you have used it before.

See [the manual test plan](TESTING.md) for current regression checks.
