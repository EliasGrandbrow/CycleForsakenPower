# Manual in-game checks

Use a test character with no selected power and no previous trophy interactions, in a world where Eikthyr and The Elder are defeated. Keep their trophies available and another world available for the isolation check. Use F8 below, or your configured cycle key. Record the Valheim build, mod build, other enabled mods, and actual results.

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

## Input and client installation

1. With two powers unlocked, press F8 while typing in chat and while each of these interfaces is open: console, text input, menu, inventory/crafting, shop, and text viewer. Expect no power change. Close the interface and check that F8 works again.
2. With two powers unlocked, change `Controls.CycleKey` in `BepInEx/config/zortnag.cycleforsakenpower.cfg` and save. Run `cycleforsakenpower reload` in the game console, then close the console. Expect a success message, the new shortcut to cycle powers, and F8 to stop doing so. Close the game, change the shortcut again in the configuration file, and relaunch. Expect the newly configured shortcut to work without running reload.
3. Repeat trophy selection and cycling on a remote test server that does not have the mod installed. Check that another player without the mod can join and play normally. Inspect `BepInEx/LogOutput.log` for plugin or Harmony errors.

// [todo] Run this scenario in game and record the results; documentation and build checks alone do not verify gameplay.
