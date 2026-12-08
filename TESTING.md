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

## Unlock and cycle

1. Before interacting with any trophy, press F8 several times. Expect no power to become selected and no plugin errors in `BepInEx/LogOutput.log`.
2. Mount and select Eikthyr's trophy at the stones. Wait for the selection to finish, then press F8 several times. The Elder is defeated but its trophy has not been selected: expect Eikthyr to remain selected and The Elder never to appear in the cycle.
3. Mount The Elder's trophy without selecting its power and repeat. Expect the same result: mounting alone does not add The Elder to the cycle.
4. Select The Elder through its trophy and wait for completion. Press F8 twice. Expect Eikthyr, then The Elder. If more powers are unlocked, check their progression order and the return from the last to the first.
5. Activate a power, note the remaining cooldown, and switch powers. Record the cooldown before and after switching and compare with selecting a power at the stones. The mod delegates this behavior to the game and does not restore a saved timer. Check that cycling adds no extra on-screen message.

## Save and isolation

1. Save and log out. Rejoin with the same character and world. Expect the same unlocked powers to cycle without selecting them at the stones again.
2. In world A, unlock only Eikthyr and The Elder through their trophies. In world B, use the same character to unlock only Bonemass and Moder. Select Moder in B, then enter A with Moder still selected. Press F8: expect Eikthyr. Continue cycling: expect only Eikthyr and The Elder, never Bonemass or Moder.
3. Leave A with The Elder selected and enter B. Press F8: expect Bonemass. Continue cycling: expect only Bonemass and Moder, never Eikthyr or The Elder. The power carried into a world must not be added to that world's cycle merely by entering or cycling.

## Input and configuration

1. With two powers unlocked, open the inventory/crafting interface and press F8. Expect powers to cycle while the inventory stays open. Open the build menu with its search field visible but not focused: expect cycling to work. Focus the search field and press the shortcut: expect no power change. Remove input focus and check that cycling works again. Repeat with the console and pause menu: expect no power change. Close each interface and check that F8 works again.
2. With two powers unlocked, change `Controls.CycleKey` in `BepInEx/config/zortnag.cycleforsakenpower.cfg` and save. Run `cycleforsakenpower reload` in the game console, then close the console. Expect a success message, the new shortcut to cycle powers, and F8 to stop doing so. Close the game, change the shortcut again in the configuration file, and relaunch. Expect the newly configured shortcut to work without running reload.

Multiplayer and additional interface scenarios are outside the current manual test scope.

## Reported results

- The user confirmed trophy-based unlock requirements, cycle order, and cooldown behavior.
- The user confirmed that unlocked powers persist after restarting the game.
- The user confirmed that cycle lists remain isolated between worlds A and B.
- The user confirmed shortcut changes through cycleforsakenpower reload and configuration loading after restarting the game.
- The user verified the updated DLL's behavior in the build menu, inventory, console, and pause menu: cycling works in the build menu and inventory and is blocked in the console and pause menu.
- The user confirmed that cycling is blocked while the build-menu search field has input focus.

All checks in the current manual test scope have been reported as passed by the user. Multiplayer, the separate boss-death-event scenario, and additional interfaces remain outside this scope. The Valheim build and exact tested DLL identifier were not recorded with these confirmations.
