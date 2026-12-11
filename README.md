# Forsaken Power Wheel

<table>
<tr>
<td align="center" valign="top" width="300">
<img src="https://raw.githubusercontent.com/EliasGrandbrow/ForsakenPowerWheel/75ed0ec3248abc65e12fef6ff442396bc113f421/docs/images/power-wheel-illustration.png" alt="A hand-drawn power wheel with a Viking choosing between the Forsaken" width="300"><br>
<em>Forsaken powers. Now pocket-sized.</em>
</td>
<td valign="top">
<p>You've been running with Bonemass ever since you unlocked it. Now you're crossing half the map and wish you had Eikthyr. You're sailing into a headwind and want Moder. You're sowing crops and could use Yagluth's Farming bonus. Each time, changing powers means another trip to the sacrificial stones.</p>
<p>And when you finally do switch to one of those other powers, you forget to switch back. The next fight starts, you reach for Bonemass, and remember that you still have your chopping power selected.</p>
<p>Without portals, returning to the stones can be such a journey that changing powers is barely practical at all. You end up stuck with Bonemass, or whatever you happened to choose last, for the rest of the expedition.</p>
<p>Select your powers at the stones once, then hold your power activation input to open a power wheel wherever you are. Spend more time sailing, exploring, and tending your base, and less time commuting to the stones.</p>
<p>Honestly, this feels like it should be part of the base game. Being able to switch powers gives you a reason to use the whole collection, instead of sticking with one and missing out on all the useful things the others can do.</p>
</td>
</tr>
</table>

## What it does

<table>
<tr>
<td valign="top">
<p>By default, hold the game's power input for 0.33 seconds to open the wheel: <strong>F</strong> on keyboard, <strong>D-pad down</strong> in the default controller layout, or <strong>both stick buttons</strong> in alternative layouts. The keyboard input follows your in-game power binding.</p>
<p>Choose a power with the mouse or controller and confirm to equip it. Tap the power input to activate your current ability.</p>
<p>Switching powers plays the stone's selection effect without activating the ability or resetting its cooldown. Power activation is blocked until the switch finishes.</p>
<p>To claim a power, select it at its stone and wait for the selection to finish.</p>
<p>Powers available in the wheel are remembered separately for each character in each world.</p>
<p>Choose between two icon styles: rendered trophy models or the game's original trophy icons.</p>
</td>
<td align="center" valign="top" width="380">
<a href="https://raw.githubusercontent.com/EliasGrandbrow/ForsakenPowerWheel/75ed0ec3248abc65e12fef6ff442396bc113f421/docs/images/power-wheel.png"><img src="https://raw.githubusercontent.com/EliasGrandbrow/ForsakenPowerWheel/75ed0ec3248abc65e12fef6ff442396bc113f421/docs/images/power-wheel.png" alt="Power wheel with the first two Forsaken powers unlocked" width="380"></a><br>
<em>Power wheel with the first two Forsaken powers unlocked.</em>
</td>
</tr>
</table>

## Configuration

You can customize the controls and artwork in `BepInEx/config/zortnag.forsakenpowerwheel.cfg`, created on first launch.

Save your changes, then run `forsakenpowerwheel reload` in the game console to apply them without leaving the world. Restarting the game also loads the changes.

Choose an opening mode with `Controls.OpenMode`:

- **`HoldPower` (default):** hold your usual power input to open the wheel, including on a controller, with no extra binding needed. A short press activates the power on release instead of on press.
- **`SeparateKey`:** open the wheel with `WheelKey` (F8 by default). Power activation keeps its original timing. Choose this if you prefer activation on press.
- **`Both`:** hold the power input or open the wheel instantly with `WheelKey`. Short presses of the power input still activate on release.

`WheelKey` applies to SeparateKey and Both. `PowerHoldSeconds` sets the hold duration for HoldPower and Both, from 0.1 to 2 seconds (default 0.33).

Set `IconPack` to `Rendered` (default) for trophy model images or `Original` for the game's standard trophy icons.

## Installation

Client-side only: no installation needed on the server or other players' clients.

- **Manual installation.** Install BepInEx 5 for Valheim, create a `ForsakenPowerWheel` folder under `BepInEx/plugins`, and copy `ForsakenPowerWheel.dll` into it.
- **Mod manager.** Follow your mod manager's installation instructions.
