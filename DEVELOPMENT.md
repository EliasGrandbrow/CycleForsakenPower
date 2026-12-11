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

Plugin owns BepInEx initialization, console configuration reload, Harmony registration, and cleanup. Runtime owns a shared PowerSelection instance, injects it into Controller and PowerInput, updates it explicitly before the wheel and shortcut handling each frame, and disposes it during runtime cleanup. Controller owns wheel presentation and selection confirmation; PowerInput reads PowerSelection.IsPending directly to guard activation. State accessors only read state and never process selection deadlines. WheelInput handles the separate wheel shortcut. InputContext owns the shared UI/text-focus checks and is queried directly by Controller and PowerInput. Initialization failure disables the plugin and attempts both runtime disposal and patch removal independently; a cleanup failure does not skip the remaining cleanup steps.

Shortcut polling uses BepInEx UnityInput to check the main key and required modifiers while allowing other held keys. KeyboardShortcut.IsDown is intentionally not used: its exact-combination check rejects movement and sprint keys held alongside the wheel shortcut.

Build paths default to the standard Windows Steam installation and Thunderstore Mod Manager's Default Valheim profile. For other installations, set `GamePath` to the folder containing `valheim_Data` and `BepInExCore` to the folder containing `BepInEx.dll` and `0Harmony.dll`:

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\ValheimProfile\BepInEx\core'
```

## Shared tooling and packaging

The local format.ps1 and analyze.ps1 delegate to ../scripts. Keep that folder next to the repository. Formatting uses the pinned CSharpier version in ../scripts/.config/dotnet-tools.json. Analysis uses the shared diagnostics and discovers root C# projects and projects in folders ending in Checks. Build scripts remain local to each repository.

The repository-root manifest.json contains package metadata and dependencies. ./manifest.ps1 synchronizes its version from ForsakenPowerWheel.csproj; a successful ./build.ps1 also runs it. BepInEx and assembly versions use the same project version. This does not create or publish a release ZIP. The mod has not had its first release; keep the current 1.0.0 version during development.

Thunderstore artwork is icon.png (256x256 with transparency); its source is docs/images/power-wheel-thumbnail.png. Include the root icon in release packages.

## Persistence and game integration

Harmony is supplied by BepInEx; Jotunn is not required. Disable other mods providing the same power-selection functionality and replace earlier DLLs rather than keeping multiple copies.

The mod uses GUID zortnag.forsakenpowerwheel, config file zortnag.forsakenpowerwheel.cfg and the same GUID prefix for per-world character discovery keys. A postfix on ItemStand.DelayedPowerActivation records completed stone selections in Player.m_customData per world UID. Keys use selectedAtStone.v1 and power IDs; picking up or mounting trophies does not unlock powers. No legacy data/config migration is provided. Internal namespace/resource names are implementation details. The unreleased CycleKey config key has been replaced by WheelKey.

Player.Save writes m_guardianPower; Player.Load reads it and calls SetGuardianPower. The mod does not change the selected power on world entry. World-specific discovery and the carried selected power are independent.

PowerSelection reuses the chosen power's ItemStand.m_activatePowerEffects, m_activatePowerEffectsPlayer and m_powerActivationDelay, then calls Player.SetGuardianPower. It does not activate the ability or change cooldown. Missing stand data refuses selection. An application exception is logged and removes only that selection; later selections continue and its effects finish naturally. Runtime disposal destroys all still-live owned selection effects and clears pending state. The mod does not increment the game power-selection statistic. Death or destruction of the tracked player clears all pending selection deadlines before any power can be applied. Live effects are tracked separately from deadlines, including after successful or failed application. On death, Dispose clears all pending changes and destroys every tracked live effect through network-aware cleanup, including effects from completed changes. Effects are intentionally cut off rather than detached. Teleport, sleep, cutscene, player/world changes and external power changes do not otherwise trigger automatic cancellation. New selections still use CanSelect guards.

Pending selections do not block reopening. The mod immediately treats the last confirmed power as selected: the wheel highlight, center artwork and duplicate-choice check use this logical selection rather than the power still installed in Player. Reconfirming it creates no new effects or delay. Every different valid choice starts independent native effects and a scaled-time deadline, including a return to the still-installed power. Each deadline applies its own power; later choices do not cancel earlier ones. Update processes due selections in insertion order. Invalid choices preserve all pending selections. Application errors do not cancel other pending selections or destroy their effects. Disposal clears pending selections and destroys all tracked live effects. External power changes do not prevent pending selections from applying at their deadlines. Completed effects retain their native lifetimes. Normal completion does not refresh the wheel because it already displays the logical selection. Application errors, death and disposal do not refresh the wheel. After a final application error, reopening the wheel reads the installed power. TrophySelectionPatch refreshes the wheel after stone discovery.

PowerInput blocks normal local power activation while any selection deadline remains pending. SeparateKey checks the guard before immediate activation; hold-enabled modes check it throughout the gesture. Blocked input is not queued. Direct external StartGuardianPower calls remain immediate and are not guarded. PowerInput remembers whether a tracked press overlapped a pending selection, preventing activation on release after the selection ends; holding can still open the wheel. Blocking ends at completion of all selection delays, independently of residual particles.

SetGuardianPower changes the local selected power/hash/status-effect reference without server approval. Ability activation still uses native StartGuardianPower/ActivateGuardianPower, cooldown and area effects. This supports client-only installation; multiplayer runtime verification remains pending in TESTING.md.

## Native radial UI

Death-during-selection diagnostics on Valheim 1.0.32 identified fx_GP_Player as a valid network ZDO without a live scene instance. ZNetScene.IsAreaReady waits for that instance indefinitely. Inspected game IL confirms that ZNetView.OnDestroy does not remove its ZDO, while ZNetScene.Destroy removes the scene registration and destroys an owned ZDO; TimedDestruction uses ZNetScene.Destroy. Therefore use ZNetScene.Destroy to remove all tracked effects on death and explicit cleanup (falling back to Unity Object.Destroy only when the network scene is absent). Removing deadlines alone does not prevent this stall. The temporary readiness diagnostic patch has been removed; death cleanup still needs in-game confirmation. Native Game.Shutdown calls ZNetScene.Shutdown before ZNet.Shutdown; scene shutdown resets ZDO references, destroys scene instances and clears its instance table. Full world exit differs from respawn, which keeps the network scene alive. The previously reported pause-and-exit check passed; multiplayer exit remains part of runtime verification.

The wheel reuses Hud.instance.m_radialMenu, RadialBase, IRadialConfig, the emote-element prefab, segment shader, cursor capture, input blocking and animations. Root OpenRadialConfig initializes native state/death cleanup; a scoped patch redirects our opening to RadialConfig. Native RadialBase.Awake deactivates its object, so Toggle activates it before Open. EnsureRadialData finds RadialDataInitializer's serialized _dataObject under Hud and initializes it even when the UI is inactive.

Seven equal segments override the native 8/12 layout only for our config. The wheel rotates clockwise by half a sector, putting Moder at the bottom; mouse/controller directions are transformed accordingly. Native reparenting preserves world rotation, so elements reset local rotation after ConstructRadial and icons are kept upright. Hover/release/flick auto-confirm is disabled, hints are hidden temporarily, and native LastUsed is not replaced. Closing/disposal restores owned UI changes; other radial menus retain their controls and layout.

IconProvider loads embedded Rendered PNGs or native Original trophy sprites. Only owned sprites/textures are cached and disposed; failed resource loads fall back to the trophy sprite and log once. Both builds use matching EmbeddedResource names. Pack changes apply on the next opening; sectors and center use the same pack.

Wheel scale is fixed at 1.0 for Rendered and 0.6 for Original, multiplied by the native root scale while our wheel is active. IconLayout preserves aspect ratio and divides dimensions by captured wheel scale, keeping artwork size independent of wheel geometry. Original artwork is capped at its native sprite rectangle. Baseline sizeDelta is restored before each sizing pass and on close to prevent accumulation. Center artwork has a fixed 1.5 size multiplier; its hit-test circle is unchanged. Center hit testing uses TransformVector to account for wheel scale.

UI regression steps and pending game verification live in TESTING.md; build/style checks do not establish UI correctness.

## Power activation input

PowerInputPatch replaces the single StartGuardianPower call inside Player.Update and advances PowerInput in a postfix on that same update. StartGuardianPower itself is unpatched; direct external calls remain immediate even while selections are pending. The replacement preserves the bool stack contract, instruction labels and exception blocks. The return value at this call site is discarded; it is not a Harmony Prefix skip flag. A call-count mismatch throws during initialization; existing cleanup removes the plugin's patches.

PowerInput captures GP, JoyGP or the alternative layout's stick combination. Short presses activate on release; holds open the wheel without activation. Both stick buttons must be released to rearm. Cancellation consumes a gesture until release. PowerInput also polls the native power actions while Controller.IsOpen, because the normal Player.Update activation call may be gated by the radial UI. After all relevant power buttons are released, a fresh power press closes only our wheel immediately in every opening mode. The closing gesture is tracked as consumed until release, preventing activation or reopening after close. Alternative controller layouts require both sticks to be released before closing can rearm. Existing native radial close controls remain unchanged. The native TakeInput guard is reused through a cached delegate; context replacement resets tracking.

Controls.OpenMode selects HoldPower (default), SeparateKey or Both. UsesPowerHold/UsesWheelKey gate new input. SeparateKey immediately calls the unpatched StartGuardianPower when no selection is pending. An already tracked hold completes under its original handling despite a mode change; no mode-change tracking/reset is performed. Normal cancellation guards still apply, including TakeInput while the console is open. The Harmony patch stays installed across modes. User-facing defaults and applicable settings are documented in README.md.

### Compatibility review after a Valheim update

The hold handler reconstructs the input source from known game logic; StartGuardianPower does not receive that source as an argument. A successful transpiler application proves only that Player.Update still has exactly one matching call. It does not prove that the game's input actions, layout rules, or press/release semantics still match PowerInput. An update can silently break hold tracking while the patch continues to load.

When checking compatibility with a new Valheim build, inspect the installed game assemblies and compare all of the following against PowerInput and PowerInputPatch:

1. Locate the native input call to Player.StartGuardianPower. Confirm it remains in Player.Update, occurs exactly once there, and still has the instance-Player/bool-return stack contract used by the static replacement. Check the surrounding input and UI guards as well as the call itself. A mismatch currently disables the whole plugin through initialization cleanup.
2. Inspect ZInput action registration and Player's activation condition. The current baseline is GetButtonDown("GP") for keyboard; InputLayout.Default with GetButtonDown("JoyGP") for the default controller layout; and IsNonClassicFunctionality() with both GetButton("JoyLStick") and GetButton("JoyRStick") for Alternative1 and Alternative2. Controller activation also requires IsGamepadActive() and no JoyAltKeys. Do not assume these names or conditions are permanent.
3. Confirm what IsNonClassicFunctionality means and whether new layouts, rebindable combinations, or a unified power action have been introduced. Check that Begin identifies the actual source and IsHeld/IsFullyReleased track the same gesture. Check GetButton/GetButtonDown semantics and that the game has not moved power activation to release or added its own hold behavior.
4. Review Player.TakeInput and any new activation guards. Our deliberate policy is to keep an accepted gesture despite subsequent JoyAltKeys or active-device changes, but cancel it on a layout change, blocked control, or player/world context loss. Distinguish intended differences from outdated assumptions.
5. Run the power-hold and opening-mode checks in TESTING.md on keyboard and every supported controller layout. Record the Valheim build, assembly findings, and actual in-game results; a successful build, call-count check, or isolated logic test is insufficient evidence of compatibility.

// [todo] Repeat this review for future Valheim updates before declaring input compatibility.
