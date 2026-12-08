# Development

## Build and checks

Use PowerShell, a .NET SDK, an installed copy of Valheim, and BepInEx 5 for Valheim.

```powershell
./format.ps1
./format.ps1 -Check
./analyze.ps1 -Check
./build.ps1
```

The formatter restores the pinned CSharpier tool on first use. The analyzer uses CycleForsakenPower.csproj and GameReferences.props to check SDK code-style diagnostics. Run ./analyze.ps1 without -Check to apply supported fixes. The existing build.ps1 remains the packaging build. The build writes `dist/CycleForsakenPower.dll`. Copy it to `BepInEx/plugins/CycleForsakenPower/` in the active client profile.

Build paths default to the standard Windows Steam installation and Thunderstore Mod Manager's Default Valheim profile. For other installations, set `GamePath` to the folder containing `valheim_Data` and `BepInExCore` to the folder containing `BepInEx.dll` and `0Harmony.dll`:

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Valheim' -BepInExCore 'D:\ValheimProfile\BepInEx\core'
```

## Integration notes

Disable the original CycleForsakenPower if installed. When upgrading a previous Clean build, replace its DLL instead of keeping both copies. Harmony is supplied by BepInEx; Jötunn is not required.

A Harmony postfix on `ItemStand.DelayedPowerActivation` records completed trophy selections. Unlocks are stored in `Player.m_customData` per world UID and saved with the character. Switching calls `Player.SetGuardianPower`; the mod does not preserve or restore the cooldown timer.

Inspection of the installed game assemblies confirms that Player.Save writes m_guardianPower into character data, and Player.Load reads it and calls SetGuardianPower. The mod does not change the selected power on world entry. On a subsequent entry into world B, the user observed The Elder still selected and reconsidered the earlier report of an automatic change to Eikthyr. That earlier observation is not a confirmed reproducible defect.

// [todo] Complete the remaining manual checks in [Testing](TESTING.md). Reported results and excluded scenarios are recorded there.

## Shared tooling

The local format.ps1 and analyze.ps1 delegate to ../scripts. Keep that folder next to the repository. Formatting uses the CSharpier version pinned in ../scripts/.config/dotnet-tools.json and this repository's formatting configuration. Analysis uses the shared diagnostics and discovers this repository's root C# projects and projects in folders ending in Checks. Build scripts remain local to each repository.
