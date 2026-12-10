# Development

## Build and checks

Use PowerShell, a .NET SDK, an installed copy of Valheim, and BepInEx 5 for Valheim.

```powershell
./format.ps1
./format.ps1 -Check
./analyze.ps1 -Check
./build.ps1
```

The formatter restores the pinned CSharpier tool on first use. The analyzer uses ForsakenPowerWheel.csproj and GameReferences.props to check SDK code-style diagnostics. Run ./analyze.ps1 without -Check to apply supported fixes. The existing build.ps1 remains the packaging build. The build writes `dist/ForsakenPowerWheel.dll`. Copy it to `BepInEx/plugins/ForsakenPowerWheel/` in the active client profile.

Automatic C# source discovery is disabled. The project explicitly includes the Plugin, Input, Powers, UI, and Patches folders. Sources are grouped by responsibility: Plugin contains initialization, configuration, and runtime composition; the other folders contain input handling, power selection, the wheel interface, and Harmony patches. The direct compiler build reads the project's evaluated Compile items, so source inclusion is maintained in the project file only.

Plugin owns BepInEx initialization, console configuration reload, Harmony registration, and cleanup. Runtime composes the wheel and input services and drives their updates. InputHandler owns shortcut handling and UI/text-focus checks. Initialization failure disables the plugin and attempts both runtime disposal and patch removal independently; a cleanup failure does not skip the remaining cleanup steps.

Shortcut polling uses BepInEx UnityInput to check the main key and required modifiers while allowing other held keys. KeyboardShortcut.IsDown is intentionally not used: its exact-combination check rejects movement and sprint keys held alongside the wheel shortcut.

Build paths default to the standard Windows Steam installation and Thunderstore Mod Manager's Default Valheim profile. For other installations, set `GamePath` to the folder containing `valheim_Data` and `BepInExCore` to the folder containing `BepInEx.dll` and `0Harmony.dll`:

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\ValheimProfile\BepInEx\core'
```

## Integration notes

Disable other mods that provide the same power-selection functionality. Replace an earlier DLL instead of keeping both copies. Harmony is supplied by BepInEx; Jotunn is not required.

A Harmony postfix on `ItemStand.DelayedPowerActivation` records completed trophy selections. Unlocks are stored in `Player.m_customData` per world UID and saved with the character. The existing selectedAtStone.v1 keys and saved power IDs are unchanged.

The power wheel reuses Hud.instance.m_radialMenu, RadialBase, IRadialConfig, the native emote-element prefab, segment shader, cursor handling, mouse capture, input blocking, and open/close animations. The root OpenRadialConfig initializes the native state and death cleanup before a scoped patch redirects only our opening request to RadialConfig. Seven equal segments override the native 8/12 layout and rounded segment angles only while our config is active. Native hover auto-confirm is disabled for this wheel. Text hints are hidden temporarily and restored afterward; native LastUsed is not replaced with our elements. Other radial menus retain their normal configuration and controls.

Our wheel is rotated clockwise by half a sector so the fourth power, Moder, is centered at the bottom and Eikthyr is just right of the top centerline. Mouse and controller directions are transformed into the native wheel's coordinate system for hover and confirmation. Icons stay upright; the native wheel and center-image rotations are restored afterward.

Boss-sector icons are embedded PNG resources selected by Appearance.IconPack (Rendered by default; Original uses native game sprites). IconProvider lazily caches owned sprites and textures and releases them on runtime disposal. Missing or invalid resources fall back to the native trophy icon and are logged once. Reopening the wheel applies a changed pack; existing elements retain their sprites until then. Both the project and direct compiler build use the same EmbeddedResource logical names. The center uses IconProvider for the current or hovered power, matching sector artwork. Selection reuses that ItemStand's m_activatePowerEffects, m_activatePowerEffectsPlayer, and m_powerActivationDelay, then calls Player.SetGuardianPower. It does not activate the gameplay buff or change the cooldown. Missing native stand data is logged and the selection is refused. Pending selection is cancelled on death, teleport, sleep, player replacement, world change, or plugin disposal. An externally changed selected power is not overwritten when the delay expires.

Inspection of the installed game assemblies confirms that Player.Save writes m_guardianPower into character data, and Player.Load reads it and calls SetGuardianPower. The mod does not change the selected power on world entry.

See [Testing](TESTING.md) for the current wheel regression plan. Individual fixes still require the relevant in-game checks; build/style checks do not establish UI correctness.

## Shared tooling

The local format.ps1 and analyze.ps1 delegate to ../scripts. Keep that folder next to the repository. Formatting uses the CSharpier version pinned in ../scripts/.config/dotnet-tools.json and this repository's formatting configuration. Analysis uses the shared diagnostics and discovers this repository's root C# projects and projects in folders ending in Checks. Build scripts remain local to each repository.

The native RadialBase.Awake deactivates its object. Toggle activates the object before calling Open so first-use Awake cannot undo Open's activation. Native element reparenting preserves world rotation; power elements reset local rotation after ConstructRadial to avoid inherited compensation under the rotated wheel root. Verify F8 before ever opening T in a fresh session, even sector geometry after T, repeated opens, and native T after closing our wheel.

Original artwork comes directly from PowerDefinition.TrophyIcon and is never added to the owned sprite cache. IconLayout caps icon dimensions at the native sprite rectangle, preserves aspect ratio, and restores original UI sizeDelta on close so the shared emote wheel and other packs retain their sizes. Verify both sectors and center, switching packs, and native T after closing F8.

The pack-specific fixed wheel scale (Rendered 1.0, Original 0.6) multiplies the radial root's original localScale only while our wheel is active. Disposal restores the native scale. Center hit testing uses TransformVector and follows the scaled radius. Test both pack sizes with mouse/controller and reopen native T afterward. RadialDataInitializer.Awake supplies RadialData.SO but can live on inactive UI; EnsureRadialData reads its serialized _dataObject under Hud and calls RadialData.Init before first Open, avoiding the previous early return on null SO. First F8 in a fresh session without T still requires in-game verification.

IconLayout divides artwork dimensions by the opening's captured wheel scale, so root scaling changes geometry and spacing without shrinking sector or center icons. It restores baseline dimensions before each application to avoid cumulative scaling, and restores original sizeDelta on close. Verify intended icon sizes for both fixed pack scales, repeated hover changes, Original sprite bounds and native T restoration.

A fixed factor of 1.5 multiplies only the center Image dimensions after native sprite sizing and wheel-scale compensation. Baseline sizeDelta is restored before each update and on close, preventing accumulation while hovering. It does not change the ElementInfo circle or center hit-test radius. Verify both Original and Rendered, repeated hover changes, reload, and native T restoration.

The unreleased mod uses GUID zortnag.forsakenpowerwheel, config file zortnag.forsakenpowerwheel.cfg and the same GUID prefix for per-world character discovery keys. No legacy command alias or data/config migration is provided. Visit the stones again to unlock powers under the new identity. The internal namespace and resource identifiers are implementation details.

After a native stone selection completes and its unlock is recorded, TrophySelectionPatch refreshes the existing open wheel elements. Controller updates sprite visibility, selectable-element mapping and current-power highlight together, then refreshes center artwork. No radial reconstruction or opening animation is needed. The refresh requires the same player/world context and does not affect a closing wheel or native menus.

Client-side integration: the wheel calls the native Player.SetGuardianPower after the selection delay. SetGuardianPower updates the local selected power/hash/status-effect reference; it does not request server approval to select at a stone. Actual ability activation remains the native StartGuardianPower/ActivateGuardianPower path and uses native cooldown and area effects. This supports client-only installation with an unmodified server; a multiplayer runtime pass has not been recorded.

## Thunderstore manifest

The repository-root `manifest.json` contains package metadata and dependencies. `./manifest.ps1` synchronizes its version from `ForsakenPowerWheel.csproj`; a successful `./build.ps1` also runs it. Edit the project Version property rather than manifest.version_number. BepInEx and assembly versions use the same project version. This does not create or publish a release ZIP.

The selected Thunderstore artwork is `icon.png` at the repository root (256x256 PNG with transparency). Its full-resolution source is `docs/images/power-wheel-thumbnail.png`. Include the root icon in release packages.

## Power activation input

### Compatibility review after a Valheim update

The hold handler reconstructs the input source from known game logic; StartGuardianPower does not receive that source as an argument. A successful transpiler application proves only that Player.Update still has exactly one matching call. It does not prove that the game's input actions, layout rules, or press/release semantics still match PowerInput. An update can silently break hold tracking while the patch continues to load.

When checking compatibility with a new Valheim build, inspect the installed game assemblies and compare all of the following against PowerInput and PowerInputPatch:

1. Locate the native input call to Player.StartGuardianPower. Confirm it remains in Player.Update, occurs exactly once there, and still has the instance-Player/bool-return stack contract used by the static replacement. Check the surrounding input and UI guards as well as the call itself. A mismatch currently disables the whole plugin through initialization cleanup.
2. Inspect ZInput action registration and Player's activation condition. The current baseline is GetButtonDown("GP") for keyboard; InputLayout.Default with GetButtonDown("JoyGP") for the default controller layout; and IsNonClassicFunctionality() with both GetButton("JoyLStick") and GetButton("JoyRStick") for Alternative1 and Alternative2. Controller activation also requires IsGamepadActive() and no JoyAltKeys. Do not assume these names or conditions are permanent.
3. Confirm what IsNonClassicFunctionality means and whether new layouts, rebindable combinations, or a unified power action have been introduced. Check that Begin identifies the actual source and IsHeld/IsFullyReleased track the same gesture. Check GetButton/GetButtonDown semantics and that the game has not moved power activation to release or added its own hold behavior.
4. Review Player.TakeInput and any new activation guards. Our deliberate policy is to keep an accepted gesture despite subsequent JoyAltKeys or active-device changes, but cancel it on a layout change, blocked control, or player/world context loss. Distinguish intended differences from outdated assumptions.
5. Run the power-hold and opening-mode checks in TESTING.md on keyboard and every supported controller layout. Record the Valheim build, assembly findings, and actual in-game results; a successful build, call-count check, or isolated logic test is insufficient evidence of compatibility.

// [todo] Repeat this review for future Valheim updates before declaring input compatibility.

PowerInputPatch replaces only the single StartGuardianPower call in Player.Update and advances PowerInput in a postfix on that same update. StartGuardianPower itself is unpatched; external calls remain immediate. The replacement preserves the bool stack contract and instruction labels/exception blocks. A call-count mismatch throws during initialization, causing existing plugin cleanup to remove its patches. PowerInput tracks GP, JoyGP, or both stick buttons, delays short presses until release, and consumes holds after opening the wheel. Both stick buttons must be released to rearm. Cancellation consumes the gesture until release. The native TakeInput check is reused through a cached delegate. Context replacement resets tracking.

// [todo] Verify all three input paths and cancellation cases in game; static checks do not establish controller behavior.

Controls.OpenMode selects HoldPower (default), SeparateKey or Both. UsesPowerHold and UsesWheelKey gate the input paths. In SeparateKey, the replacement immediately calls the unpatched StartGuardianPower. OpenMode is checked only for new gestures. An already tracked hold continues under its original handling even if the mode changes; no mode-change tracking or reset is performed. Normal cancellation guards still apply, including TakeInput while the console is open. WheelKey replaces the unreleased CycleKey configuration key without migration; PowerHoldSeconds remains configurable and applies only to hold-enabled modes. The Harmony patch stays installed across mode changes, but does not delay fresh native activation in SeparateKey.

Pending power selection does not block opening the wheel. Opening or cancelling preserves the pending coroutine. Confirming the same pending power preserves its original delay and effects; confirming another valid power cancels the old coroutine/effects before starting a full new native delay. Confirming the already installed power cancels the pending replacement without new effects. Invalid selections or missing stand data leave the pending selection intact. Completion refreshes open wheel artwork and current-power highlights through Controller.RefreshUnlockedPowers. Existing context-loss and external-power-change guards remain in force.
