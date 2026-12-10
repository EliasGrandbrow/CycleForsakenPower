# Manual in-game checks

Set Controls.OpenMode to Both for the F8 checks below. Use a disposable character and two test worlds, A and B. Close the console before pressing F8. Record the game/mod build and results when repeating this regression plan.

The user reported that all checks in this manual plan passed on 2026-12-09. A shared world with other players has not been tested; see the pending multiplayer check below.

## Setup

Enable the Steam launch option `-console`. In world A, enter these commands separately in F5:

```text
devcommands
setkey defeated_eikthyr
setkey defeated_gdking
listkeys
spawn TrophyEikthyr 1
spawn TrophyTheElder 1
```

The defeat keys deliberately establish progression without unlocking either power. Pick up the trophies. Mount them at the corresponding sacrificial stones when instructed below. Picking up or mounting a trophy must not unlock its sector; only completing selection at its stone does.

For world B, use the same character and spawn:

```text
devcommands
spawn TrophyBonemass 1
spawn TrophyDragonQueen 1
```

`TrophyDragonQueen` is Moder. Defeat keys are not required for this isolation test. Do not use `setpower` to unlock sectors: it bypasses the stone-selection hook.

## First opening and empty wheel

1. In a fresh game session, enter A and press F8 before ever opening the native wheel on T. F8 must open immediately without requiring T first. Repeat after restarting the game.
2. With no powers discovered in this world, expect seven empty, unselectable sectors. Opening, holding/releasing F8, and cancelling must not change the selected power. If the character already carries a power, its trophy remains visible in the center even if its sector is locked here; with no selected power the center has no trophy.
3. Close using F8, Escape, and a center click on separate openings. The game must continue running, the cursor must be released afterward, and no attack or build action should leak through.

## Discovery and live refresh

1. Mount Eikthyr without selecting it: its sector stays empty. Start selection at the stone and open F8 before the native delay completes. At completion, the icon must appear in the existing wheel, the sector must become selectable, and the current-power highlight must update without closing or replaying the opening animation.
2. Repeat with The Elder. Existing icons must remain intact. Hover either unlocked sector and return to the center: center artwork follows the hovered power, then returns to the selected power. A locked sector must reveal no new trophy or name.
3. Close the wheel before a stone selection completes; reopening afterward must show the newly discovered power. Remove a mounted trophy after discovery: its unlock must remain.

## Selection and cancellation

1. With The Elder selected, click Eikthyr. Expect the wheel to close, native stone-selection effects to play, and the power to change after the native delay. Repeat in the other direction. Selecting the current power closes without replaying effects. Empty-sector clicks do nothing.
2. During a pending switch, reopen the wheel with F8 or the native power hold. Opening/cancelling alone must preserve the pending selection and its delay. Confirm the same pending power: its delay and effects must not restart. Select another unlocked power: cancel the old coroutine/effects and start the new selection with its full native delay; only the latest choice may apply. Select the currently installed power: cancel the pending replacement without new effects. Invalid/locked choices must preserve the pending selection. Leave the wheel open until selection completes: center artwork and the current-power highlight must update. Switching must not activate the combat buff or independently reset cooldown. Compare with selection at the stones.
3. Start a switch and die or leave the world before completion. It must not be applied after respawn or in another world. A later selection must work normally.

## Layout, artwork and native wheel

1. Check all seven equal sectors, clockwise from upper right: Eikthyr, The Elder, Bonemass, Moder, Yagluth, The Queen, Fader. Moder is centered at the bottom. Icons stay upright; sectors share one center and must not become displaced after using T.
2. Check both sides of sector boundaries, including the last/first boundary. Hover and a quick click must select the same available power. Hovering alone must not confirm.
3. In `BepInEx/config/zortnag.forsakenpowerwheel.cfg`, switch `Appearance.IconPack` between `Rendered` and `Original`, run `forsakenpowerwheel reload`, close the console and reopen F8. Rendered uses model captures with added eye light for The Elder and Moder; Original uses native inventory sprites. No generated pack or scale setting is available.
4. Rendered wheel scale is fixed at 1.0; Original at 0.6. Sector icons retain their intended screen sizes and aspect ratios. The center uses the same pack with a fixed 1.5 multiplier. Repeated hovering and reopening must not accumulate scaling. Confirm center cancellation still uses the circle rather than the enlarged artwork bounds.
5. Close F8 and open T. Native layout, icon sizes, rotation, hints, selection and animation must remain normal. Alternate several times, including after a confirmed power change. Native hover/release preferences must not cause automatic confirmation in our wheel.

## Character saves and world isolation

1. In A, discover only Eikthyr and The Elder. Save, log out and rejoin: discoveries and the selected power must persist without another stone visit.
2. Enter B before discovering anything there. The carried power remains selected and visible in the center, but all sectors are locked. Opening or cancelling must not unlock or reset it.
3. Discover only Bonemass and Moder in B, then return to A carrying Moder. Only A's Eikthyr and Elder sectors are available; the carried Moder still appears in the center. Return to B carrying Eikthyr: only B's two sectors are available. Selecting through the wheel must not record a stone discovery in either world.

## Input and configuration

1. Open and use F8 in the inventory and build menu. A visible but unfocused build-search field must allow it; a focused text field, chat input, console or pause menu must block it. After leaving the blocking UI, F8 must work again.
2. With a hammer equipped, select/cancel without placing or destroying anything or changing the selected building piece. Power selection must not attack or activate the buff.
3. Test F8 while holding W, W+D and Shift+W. Change `Controls.WheelKey`, reload, and confirm the new shortcut replaces F8. Required modifiers must be respected while extra movement keys remain allowed. An empty shortcut must do nothing. Restart and verify configuration persists.

Inspect `BepInEx/LogOutput.log` for plugin, Harmony, artwork-loading and radial-menu errors. The multiplayer check below remains pending. Dedicated boss-death-event testing is outside this manual pass.

## Pending: shared world with other players

This scenario has not been verified. Use two clients in the same world: only player A installs Forsaken Power Wheel; player B runs without it. Record whether the world is hosted by a player or a dedicated server.

1. A claims two powers at the stones. Position B nearby with a clear view of A.
2. A opens F8 and selects a different power. B must see the normal burst/visual effects of power selection at A's position. A's power must change after the native delay, without activating the ability or independently resetting its cooldown. B's selected power must remain unchanged.
3. Repeat in both directions. Neither client nor the server should report missing-prefab/RPC errors, disconnect, leave persistent effect objects, or disrupt movement and other interactions. B must not need the mod to observe the effect.
4. A opens and cancels the wheel, then selects the already current power. Neither action should produce a selection burst for B or change either player's power.
5. Activate A's newly selected ability using the normal game control and verify its ordinary shared effects and cooldown, without duplicate activation caused by the preceding switch.

The local use of native effects is not proof that their visibility is synchronized to another client. Do not mark this scenario passed until both players have observed the results in game.

## Power activation hold (pending in-game verification)

// [todo] Run these checks with keyboard and both controller layout families.

1. Tap the power input: activation starts on release, exactly once. Hold beyond PowerHoldSeconds: the wheel opens without activating the ability and stays open after release. Select and confirm, or cancel.
2. Rebind the keyboard power action and repeat. Test default D-pad down and both stick buttons in Alternative1 and Alternative2. Release either stick first; repress it while the other remains held: no second gesture until both have been released.
3. Keep the input held after confirming or cancelling the wheel: no ability activation or reopening. Repeat with no unlocked powers and while a power selection is pending.
4. During a press, open inventory, map, console or pause, die, teleport, change world or replace the local player. No delayed activation may occur on returning. Test just below and above the hold threshold.
5. F8 must still toggle directly. Native emote/radial menus and individual stick-button actions must remain functional. Direct external calls to StartGuardianPower must remain immediate.

## Opening modes (pending in-game verification)

// [todo] Verify mode switching and input gating in game.

1. With the default HoldPower mode, holding the native power input opens the wheel; F8 does nothing. Tap to activate on release. Test keyboard and all controller layouts.
2. In SeparateKey, WheelKey opens and closes the wheel. Power activation remains native and immediate; holding it never opens our wheel. An empty WheelKey does nothing.
3. In Both, both opening methods work. Required WheelKey modifiers and extra movement keys still work. PowerHoldSeconds affects only the native power input.
4. Change mode through console reload; subsequent presses must use the new mode. The console itself cancels pending input through the normal control guard. With a live config editor and no blocking UI, changing mode during a tracked hold must not cancel it: a short press still activates on release and a long hold still opens the wheel. Test HoldPower to SeparateKey and HoldPower to Both, then confirm new presses follow the new mode. Mode changes have no special capture or full-release gate.
5. Restart and confirm all settings persist. In HoldPower, changing WheelKey has no effect; in SeparateKey, changing PowerHoldSeconds has no effect.

// [todo] Verify reopening during pending selection, replacement effects and delays, and completion highlights in game.
