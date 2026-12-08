# Cycle Forsaken Power

You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.

And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.

Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.

Select your powers at the stones once, then press your configured key (**F8** by default) to cycle through them wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.

Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.

## What it does

Cycle Forsaken Power remembers powers you select by interacting with mounted boss trophies. Wait for the game's selection to finish. Walking near the stones or mounting a trophy alone does not unlock its power for cycling.

Having to visit the stones is intentional. Cycling through powers based only on world progress could let you use a newly defeated boss's power before ever claiming it at the stones. This mod keeps that journey part of progression: in each world, your character must visit the stones and select each power at least once. Defeated another boss? Bring its trophy back, mount it, and claim the power before you can cycle to it anywhere else.

Unlocked powers cycle in this order: Eikthyr, The Elder, Bonemass, Moder, Yagluth, The Queen, and Fader. Only powers selected by this character in the current world are included. The list is saved with your character. Removing a trophy does not remove its unlock.

The shortcut selects a power; use the game's usual control to activate it. Switching uses the game's own power-selection and cooldown behavior. The mod adds no on-screen messages. Cycling works in the inventory/crafting interface, build menu, shop, and text viewer. It is blocked while the console or pause menu is open, while typing in chat, or while a text input field has focus, including build-menu search. A visible search field does not block cycling unless it has input focus.

## Configuration

After the first launch, edit `BepInEx/config/zortnag.cycleforsakenpower.cfg`:

```ini
[Controls]
CycleKey = F8
```

Save your changes, then run `cycleforsakenpower reload` in the game console to apply them without leaving the world. Restarting the game also loads the changes.

## Installation

- **Manual installation.** Install BepInEx 5 for Valheim, create a `CycleForsakenPower` folder under `BepInEx/plugins`, and copy `CycleForsakenPower.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.

Only the client needs the mod.

After installing the mod, visit the sacrificial stones and select each power you want to cycle through, even if you have used it before.

## Credits

Inspired by [CycleForsakenPower by sephalon](https://thunderstore.io/c/valheim/p/sephalon/CycleForsakenPower/), with an added requirement to bring back each boss trophy and claim its power at the sacrificial stones before you can cycle to it.

All checks in the current [manual test plan](TESTING.md) have passed.
