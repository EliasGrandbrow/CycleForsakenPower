# Cycle Forsaken Power

You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.

And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.

Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.

Select your powers at the stones once, then press your configured key (**F8** by default) to open a power wheel wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.

Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.

## What it does

Cycle Forsaken Power remembers powers you select by interacting with mounted boss trophies. Wait for the game's selection to finish. Walking near the stones or mounting a trophy alone does not unlock its power for cycling.

Having to visit the stones is intentional. Cycling through powers based only on world progress could let you use a newly defeated boss's power before ever claiming it at the stones. This mod keeps that journey part of progression: in each world, your character must visit the stones and select each power at least once. Defeated another boss? Bring its trophy back, mount it, and claim the power before you can cycle to it anywhere else.

The wheel has seven fixed sectors, clockwise from the upper right: Eikthyr, The Elder, Bonemass, Moder, Yagluth, The Queen, and Fader. Moder is centered at the bottom. Unlocked sectors show their boss-trophy icons; locked sectors stay empty and cannot be selected. Unlocks belong to this character in the current world and are saved with the character. Removing a trophy does not remove its unlock.

Press F8 again or Escape to close the wheel without changing power. Click an unlocked sector to select it. The center shows the current power icon, or the hovered power icon; clicking the center cancels. Selecting the current power closes the wheel without replaying its effects. The wheel contains no names or descriptions.

Choosing a different power plays the game's trophy-selection effects and applies the power after the trophy stand's delay. Another selection cannot start while that change is pending. A quick tap of F8 opens the wheel; it no longer immediately cycles powers. Use the game's usual control to activate the selected power.

The wheel does not pause the game. It can open in the inventory/crafting interface, build menu, shop, and text viewer. It is blocked while the console or pause menu is open, while typing in chat, or while a text input field has focus, including build-menu search. A visible search field does not block it unless it has input focus.

## Configuration

After the first launch, edit `BepInEx/config/zortnag.cycleforsakenpower.cfg`:

```ini
[Controls]
CycleKey = F8

[Appearance]
IconPack = Rendered
```

Save your changes, then run `cycleforsakenpower reload` in the game console to apply them without leaving the world. Restarting the game also loads the changes.

Choose `Rendered` for game-model trophy captures (with eye glow added to The Elder and Moder), or `Original` for native inventory trophy icons. Rendered resources are included in the DLL; Original uses the loaded game sprites. Artwork changes apply the next time the wheel opens; the center uses the same pack for the current or hovered power.

## Installation

- **Manual installation.** Install BepInEx 5 for Valheim, create a `CycleForsakenPower` folder under `BepInEx/plugins`, and copy `CycleForsakenPower.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.

Only the client needs the mod.

After installing the mod, visit the sacrificial stones and select each power you want to cycle through, even if you have used it before.

The power wheel is awaiting an in-game verification pass using the updated [manual test plan](TESTING.md).

Set Appearance.IconPack to Original to use the game's native trophy sprites in both sectors and center. Their aspect ratio is preserved and they are never enlarged beyond their sprite pixel dimensions in UI units (normal game UI scaling still applies).

Appearance.WheelScale scales wheel geometry, center area and sector spacing while keeping sector and center icon screen sizes unchanged. Default: 1.0; range: 0.25 to 1.5. Try 0.6 with Original icons, then adjust. Run cycleforsakenpower reload and reopen the wheel after editing. Original icons keep their native size at every wheel scale.

Appearance.CenterIconScale changes only the center artwork: default 1.0, range 0.5 to 3.0. Try 1.5 for a larger current/hovered trophy. The center circle, cancel area and sector icons keep their sizes. This explicit multiplier can enlarge Original artwork. Reload settings with cycleforsakenpower reload.
