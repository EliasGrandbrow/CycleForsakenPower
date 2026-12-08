# Manual in-game checks

Use a test character with no selected power and no previous trophy interactions, and two fresh test worlds (A and B). Use F8 below, or your configured cycle key. Record the Valheim build, mod build, other enabled mods, and actual results.

## Prepare test worlds with console commands

Add `-console` to Valheim's Steam launch options. Start world A in single-player, open the console with F5, and run each command separately:

```text
devcommands
setkey defeated_eikthyr
setkey defeated_gdking
listkeys
spawn TrophyEikthyr 1
spawn TrophyTheElder 1
```

Check that `listkeys` includes both defeat keys. `defeated_gdking` is The Elder's world progression key. Pick up the trophies, but do not mount or select them yet. Close the console before testing F8. Continue with "Unlock and cycle" below: the first check must run with both defeat keys set and no trophy interactions.

These commands prepare boss-defeat progression and trophies without exploration or boss fights. `setkey` changes world progression flags. A separate boss-death-event test is outside the current manual test scope.

When ready for the isolation check, enter world B with the same character and run:

```text
devcommands
spawn TrophyBonemass 1
spawn TrophyDragonQueen 1
```

`TrophyDragonQueen` is Moder's trophy. Pick up and mount these trophies, then select Bonemass and Moder in turn, waiting for each selection to finish. World B does not need defeat keys for the isolation check, which tests powers selected through trophies. Keep only Eikthyr and The Elder unlocked in A, and only Bonemass and Moder unlocked in B.

Do not use `setpower` to unlock powers for these checks: it bypasses trophy selection and does not add a power to the mod's saved cycle list.

## Unlock and select

1. Before interacting with a trophy, press F8 briefly. Expect the native wheel's opening animation, seven empty sectors, no names or descriptions, and no selected-power change. Holding and releasing F8 must not select anything. Press F8 again to close, then reopen and close with Escape. Reopen and click the center to cancel. No action should pause the game or leave the cursor stuck.
2. Mount and select Eikthyr's trophy at the stones. Wait for the selection to finish. Open F8: only the Eikthyr sector should have a trophy icon, just right of the top centerline. The fourth sector, Moder, must be centered at the bottom. Icons must remain upright. The center should show the current power icon. Clicking the current-power sector should close without effects or delay. Clicking any empty sector should do nothing and leave the wheel open.
3. Mount The Elder's trophy without selecting its power. Reopen the wheel. The Elder's sector must remain empty.
4. Select The Elder through its trophy and wait for completion. Open F8. Expect Eikthyr and The Elder in their fixed clockwise positions. Hover each available sector: its power icon should appear in the center. Return to the center: the current power icon should return. Closed sectors must reveal no boss icon or name.
5. Click Eikthyr while The Elder is selected. Expect the wheel to close, the normal trophy-selection effects to play, and the selected power to change only after the native delay. Repeated F8 during that delay must not start another selection. Confirm the same behavior in the other direction. Merely opening or cancelling the wheel must never change powers.
6. Activate a power with the normal game control, record its cooldown, and choose another power through the wheel. Compare with choosing through a trophy: the selection must not activate the buff again or independently reset the timer. Choosing the already selected power must not replay effects.
7. Open the normal emote wheel with its configured key (T by default) after closing ours, and after confirming a power. Its layout, text, hints, selection, and animations must work normally. Alternate between both wheels several times. Repeat with the native radial release/hover settings enabled: our wheel must still require an explicit click, without changing the emote wheel's settings.
8. Check the first and last sectors and both sides of their shared boundary. There must be exactly seven equal sectors, no eighth slot or back-button sector, and no gap at the wraparound. Selecting must match the hovered icon, including when moving the cursor and clicking quickly.

## Save and isolation

1. Save and log out. Rejoin with the same character and world. Expect the same unlocked trophy icons without selecting them at the stones again.
2. In A, unlock only Eikthyr and The Elder. In B, unlock only Bonemass and Moder. Enter A with Moder selected: the center may show the carried current power, but only Eikthyr and The Elder sectors should be selectable. Select Eikthyr and verify that the delay completes normally.
3. Return to B with Eikthyr or The Elder selected. Only Bonemass and Moder should be selectable. Opening, cancelling, or selecting through the wheel must not add carried powers to the world's unlock list.
4. Start selecting a different power, then leave the world or die before its delay finishes. The selection must not be applied to another player, respawn, or world, and another selection must be possible in the new session.

## Input and configuration

1. With two powers unlocked, open the inventory and press F8. Expect the wheel to open, allow selection, and close correctly. Repeat in the build menu with its search field visible but not focused. Focus that field: F8 must not open the wheel. Console and pause-menu blocking remain unchanged. After closing each interface, the wheel must work again.
2. Open F8 while holding a hammer and select or cancel. The confirmation click must not place or destroy a building piece. Opening the wheel must not change the selected build piece. Selecting a power must not attack or activate its buff.
3. Change Controls.CycleKey in BepInEx/config/zortnag.forsakenpowerwheel.cfg and run forsakenpowerwheel reload. The new key must open and close the wheel; F8 must stop doing so. Restart after another configuration change and verify it loads without reload.
4. Press F8 while holding W, then W+D, then Shift+W. The wheel must open and close without first releasing the movement keys. With a configured modifier combination, the required modifier must still be held, but other held keys must not block it. KeyboardShortcut.Empty must never open the wheel.

Multiplayer, the separate boss-death-event scenario, and additional interfaces are outside the current manual test scope. Inspect BepInEx/LogOutput.log for plugin, Harmony, radial-menu, and power-selection errors during this pass. These wheel checks have not yet been verified in game.

## Unlock while wheel is open

With an undiscovered power, start its selection at a mounted trophy and open F8 before the native delay completes. Its sector initially stays empty. At completion, the icon must appear without reopening the wheel, become selectable with mouse and controller, and receive the current-power highlight. Repeat with another power and verify other sectors remain unchanged. Close F8 before completion and verify reopening also shows the new unlock.
