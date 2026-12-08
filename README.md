# Forsaken Power Wheel

You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.

And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.

Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.

Select your powers at the stones once, then press your configured key (**F8** by default) to open a power wheel wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.

Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.

## What it does

Forsaken Power Wheel remembers powers you select by interacting with mounted boss trophies. Wait for the game's selection to finish. Walking near the stones or mounting a trophy alone does not unlock its power for cycling.

Having to visit the stones is intentional. Cycling through powers based only on world progress could let you use a newly defeated boss's power before ever claiming it at the stones. This mod keeps that journey part of progression: in each world, your character must visit the stones and select each power at least once. Defeated another boss? Bring its trophy back, mount it, and claim the power before you can cycle to it anywhere else.

The wheel has seven fixed sectors, clockwise from the upper right: Eikthyr, The Elder, Bonemass, Moder, Yagluth, The Queen, and Fader. Moder is centered at the bottom. Unlocked sectors show their boss-trophy icons; locked sectors stay empty and cannot be selected. Unlocks belong to this character in the current world and are saved with the character. Removing a trophy does not remove its unlock. If you open the wheel while a stone selection is still completing, its sector gains an icon and becomes selectable as soon as the selection finishes.

Press F8 again or Escape to close the wheel without changing power. Click an unlocked sector to select it. The center shows the current power icon, or the hovered power icon; clicking the center cancels. Selecting the current power closes the wheel without replaying its effects. The wheel contains no names or descriptions. It can open with no powers discovered in this world: sectors stay empty, while a power carried from another world remains selected and visible in the center. Opening or cancelling never resets it or unlocks its sector here.

Choosing a different power plays the game's trophy-selection effects and applies the power after the trophy stand's delay. Another selection cannot start while that change is pending. A quick tap of F8 opens the wheel; holding or releasing it does not select a power. Use the game's usual control to activate the selected power.

The wheel does not pause the game. It can open in the inventory/crafting interface, build menu, shop, and text viewer. It is blocked while the console or pause menu is open, while typing in chat, or while a text input field has focus, including build-menu search. A visible search field does not block it unless it has input focus.

## Configuration

After the first launch, edit `BepInEx/config/zortnag.forsakenpowerwheel.cfg`:

```ini
[Controls]
CycleKey = F8

[Appearance]
IconPack = Rendered
```

Save your changes, then run `forsakenpowerwheel reload` in the game console to apply them without leaving the world. Restarting the game also loads the changes.

Choose one of two artwork styles:

- `Rendered` (default): game-model trophy captures, with eye illumination added to The Elder and Moder. These resources are embedded in the DLL.
- `Original`: the game's native inventory trophy icons, preserving their aspect ratios and normal sector sizes.

The center uses the same artwork as the sectors for the current or hovered power. Its icon is enlarged by a fixed factor of 1.5. Wheel geometry uses a fixed scale of 1.0 for Rendered and 0.6 for Original; sector icon screen sizes do not shrink with the smaller wheel. There are no scale settings.

## Installation

- **Manual installation.** Install BepInEx 5 for Valheim, create a `ForsakenPowerWheel` folder under `BepInEx/plugins`, and copy `ForsakenPowerWheel.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.

Only the client needs the mod.

After installing the mod, visit the sacrificial stones and select each power you want to cycle through, even if you have used it before.

See [the manual test plan](TESTING.md) for current regression checks.
