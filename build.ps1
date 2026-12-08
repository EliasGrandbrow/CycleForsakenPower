param(
    [string]$GamePath = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim',
    [string]$BepInExCore = "$env:APPDATA\Thunderstore Mod Manager\DataFolder\Valheim\profiles\Default\BepInEx\core"
)
$ErrorActionPreference = 'Stop'
$destination = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force $destination | Out-Null
$managed = Join-Path $GamePath 'valheim_Data\Managed'
$sdk = (& dotnet --list-sdks | Select-Object -Last 1)
if (!$sdk) { throw 'Install a .NET SDK first.' }
$version, $root = $sdk -split ' ', 2
$compiler = Join-Path ($root.Trim('[', ']')) "$version\Roslyn\bincore\csc.dll"
$refs = @('mscorlib.dll','System.dll','System.Core.dll','netstandard.dll','assembly_valheim.dll','assembly_utils.dll','UnityEngine.dll','UnityEngine.CoreModule.dll','UnityEngine.InputLegacyModule.dll','UnityEngine.UI.dll','Unity.TextMeshPro.dll','UnityEngine.UIModule.dll') |
    ForEach-Object { '/reference:' + (Join-Path $managed $_) }
$sources = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter *.cs -File | ForEach-Object FullName)
$sources += @('Powers','UI','Patches') | ForEach-Object { Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot $_) -Filter *.cs -File -Recurse | ForEach-Object FullName }
& dotnet $compiler /nologo /target:library /nostdlib+ /langversion:latest "/out:$destination\CycleForsakenPower.dll" $refs "/reference:$BepInExCore\BepInEx.dll" "/reference:$BepInExCore\0Harmony.dll" $sources
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }



