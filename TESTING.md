# Manual in-game checks

On 2026-12-11, the user confirmed that death and teleportation close the power wheel through the native game behavior. This confirms wheel closure only; it does not confirm the respawn/loading fix for death during a pending power change. Exact game/mod build identifiers were not recorded for this report.

On 2026-12-11, the user also confirmed that pausing and then leaving the world cancels a pending power change as expected. This verifies the combined pause-and-exit scenario; pausing alone was not reported as cancelling a selection.

On 2026-12-11, the user reported that respawn still stalls after death during a selection effect despite the death guard, while death without a pending selection respawns normally. The installed DLL matched the current built DLL by SHA-256. The inspected BepInEx log identifies Valheim 1.0.32 and ends its respawn progress at `Starting respawn` / `Local player destroyed`, without an exception. The player log later records a normal world save and exit; this is not evidence of a frozen process. Follow-up diagnostic output identified a loaded zone blocked by one missing fx_GP_Player network instance, while the pending-change death guard had already cleared the selection.

// [todo] Verify the effect-lifecycle fix: die during a selection and during overlapping selections, then also die immediately after a selection deadline while its particles remain. Effects must be removed at death, respawn must complete, pending changes must not apply after death, and fresh selection/activation must work after respawn. The temporary diagnostic patch has been removed; this correction is not yet verified in game.

Set Controls.OpenMode to Both for the F8 checks below. Use a disposable character and two test worlds, A and B. Close the console before pressing F8. Record the game/mod build and results when repeating this regression plan.

The user reported the current local in-game checks passed on 2026-12-10, including power-hold input, opening modes, pending-selection replacement and native wheel/controller interaction, using a 0.2-second hold. The default was subsequently set to 0.33 seconds to match the native radial opening threshold. Exact game/build identifiers were not recorded. This supersedes the earlier local-check report from 2026-12-09. Multiplayer has not been explicitly confirmed and remains pending below. The new 0.1-second lower bound was added after this report; verify it separately if used.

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
2. Switching selects a power; it must not activate its combat buff or independently reset cooldown. Compare behavior with selection at the stones.
3. Start a switch and externally change the installed power before its deadline. The pending switch must still apply at its deadline. Death must clear all pending changes and destroy their live effects through network-aware cleanup. No change may apply to the dead player or resume after respawn; loading must complete and a fresh selection must work. Repeat with multiple pending changes and death on a selection deadline. Teleport, sleep and player/world changes require separate verification.

## Overlapping selections and activation blocking

// [todo] Verify the independent selection deadlines, logical wheel selection and activation guard in game after this change.

1. Start A -> B and reopen the wheel through either opening method. B must already be highlighted and displayed in the center, while the HUD still shows A. Opening or cancelling must preserve the pending selection.
2. Confirm B again: no new effects or delay. With no pending selection, confirming the installed power must likewise produce no effects or blocking.
3. Quickly select B then C. Both effects must play; the HUD must change to B at B's deadline and to C at C's deadline. Keep the wheel open: it must continue showing C as selected through B's completion. Repeat with several rapid choices.
4. Starting on A, select B then A before B completes. Both choices must play effects. The game must install B and then A at their respective deadlines. Reconfirming the logically selected A must not create another selection.
5. With cooldown ready, attempt activation before the first deadline, between deadlines and during a return to A. No ability, animation or cooldown may start until all deadlines finish. A blocked tap must never activate later; a new tap after completion must work. Repeat in all opening modes, on keyboard and supported controller layouts. Press just before the final deadline and release just afterward: no activation. Holding during a pending selection must still open the wheel.
6. Externally change the installed power during overlapping selections: each pending selection must still apply at its deadline. Invalid or locked choices must leave pending selections intact. An application exception must log the failure and remove only that selection, leaving its effects to finish naturally. Later selections must still apply. Blocking must remain while any selections are pending and clear after the last is removed, including a failed last selection. Errors must not refresh the open wheel; reopening must show the installed power. Runtime disposal must clean up live effects from both pending and completed selections through network-aware destruction, without refreshing the wheel. Check logs for errors.

// [todo] Verify the death/loading fix in game, including death during overlapping selection effects and on the application deadline. Death must remove live effects and blocking must clear. Verify teleport, sleep, cutscene and player/world transitions separately; exercise independent application failures and disposal cleanup.

## Closing with the power input

// [todo] Verify in game; isolated input checks passed for keyboard, SeparateKey/hold-enabled modes and all three supported controller layouts.

1. Hold the power input to open the wheel. Continue holding and then release: it must stay open. Press again briefly: it must close immediately. Keep the closing press held beyond the opening threshold, then release: no ability activation or reopening. A subsequent fresh tap must activate normally when no selection is pending.
2. Open with WheelKey in SeparateKey and Both modes, release any power input held at opening, and close with the power input. The closing press must be consumed in both modes. Rebind the native keyboard power action and repeat: behavior must follow the binding rather than hardcoded F.
3. Repeat with JoyGP in Default layout and the two-stick combination in Alternative1 and Alternative2. Releasing only one stick after opening and pressing it again must not close; release both before a fresh combination can close. After closing, partial release and another stick press must not activate or reopen. JoyAltKeys must suppress controller power closing.
4. Check F8 (when enabled), Escape and the native radial/emote opening keys, including the user's G binding: previous closing behavior must remain. Open the game's own radial menu and press the power input: our new close behavior must not affect that menu.
5. Close during overlapping power selections: pending selections and their effects must continue. Closing must not activate the ability. After all deadlines and release of the closing press, a fresh activation must work.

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

## Separate-key input and UI blocking

Use Both mode for these checks; mode-specific behavior is covered below.

1. Open and use F8 in the inventory and build menu. A visible but unfocused build-search field must allow it; a focused text field, chat input, console or pause menu must block it. After leaving the blocking UI, F8 must work again.
2. With a hammer equipped, select/cancel without placing or destroying anything or changing the selected building piece. Power selection must not attack or activate the buff.
3. Test F8 while holding W, W+D and Shift+W. Change `Controls.WheelKey`, reload, and confirm the new shortcut replaces F8. Required modifiers must be respected while extra movement keys remain allowed. An empty shortcut must do nothing.

## Power input and opening modes

Local checks passed as reported above; keep these steps for regression testing.

1. In default HoldPower mode, F8 must do nothing. Tap the native power input: activation starts on release exactly once. Hold beyond PowerHoldSeconds: the wheel opens without activating the ability and stays open after release. Confirm or cancel, then keep holding: no reopening or ability activation. Repeat with an empty wheel and during a pending selection.
2. Rebind the keyboard power action and repeat. Test default controller D-pad down and both stick buttons in Alternative1 and Alternative2. Release either stick first, then repress it while the other remains held: no second gesture until both have been released. Subsequent JoyAltKeys or active-device changes alone must not cancel an accepted gesture.
3. During a press, open inventory, map, console or pause, die, teleport, change world or replace the local player. No delayed activation may occur on returning. Change the controller layout mid-gesture: cancel the gesture. Test just below and above the hold threshold.
4. In SeparateKey, WheelKey opens/closes the wheel; native power activation remains immediate and holding it never opens our wheel. In Both, both opening methods work. Direct external StartGuardianPower calls must remain immediate in every mode, including while selections are pending; the activation guard applies only to normal game input. Native menus and individual stick-button actions must remain functional.
5. Change mode through console reload; new presses must use the new mode. The console itself cancels pending input through the normal control guard. With a live config editor and no blocking UI, changing mode must not cancel a tracked hold: short release still activates and long hold still opens the wheel. Test HoldPower to SeparateKey and HoldPower to Both, then verify new presses follow the new mode.
6. With a fresh config, confirm PowerHoldSeconds defaults to 0.33 and IconPack to Rendered. Set PowerHoldSeconds to 0.1 and 2 seconds and verify the thresholds in hold-enabled modes. In HoldPower, WheelKey is ignored; in SeparateKey, PowerHoldSeconds is ignored. Restart and confirm mode, key, threshold and artwork settings persist. Existing configs retain their saved values.

// [todo] Verify the newly allowed 0.1-second threshold and fresh-config defaults after this change.

Inspect `BepInEx/LogOutput.log` for plugin, Harmony, artwork-loading and radial-menu errors. Dedicated boss-death-event testing is outside this manual pass. After a game update, also perform the assembly compatibility review in [Development](DEVELOPMENT.md#compatibility-review-after-a-valheim-update).

## Pending: shared world with other players

// [todo] Verify client-only effects and ability activation with two players.

This scenario has not been verified. Use two clients in the same world: only player A installs Forsaken Power Wheel; player B runs without it. Record whether the world is hosted by a player or a dedicated server.

1. A claims two powers at the stones. Position B nearby with a clear view of A.
2. A opens F8 and selects a different power. B must see the normal burst/visual effects of power selection at A's position. A's power must change after the native delay, without activating the ability or independently resetting its cooldown. B's selected power must remain unchanged.
3. Repeat in both directions. Neither client nor the server should report missing-prefab/RPC errors, disconnect, leave persistent effect objects, or disrupt movement and other interactions. B must not need the mod to observe the effect.
4. A opens and cancels the wheel, then selects the already current power. Neither action should produce a selection burst for B or change either player's power.
5. Activate A's newly selected ability using the normal game control and verify its ordinary shared effects and cooldown, without duplicate activation caused by the preceding switch.

The local use of native effects is not proof that their visibility is synchronized to another client. Do not mark this scenario passed until both players have observed the results in game.
