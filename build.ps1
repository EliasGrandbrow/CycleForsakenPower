param(
    [string]$GamePath = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim',
    [string]$BepInExCore = "$env:APPDATA\Thunderstore Mod Manager\DataFolder\Valheim\profiles\Default\BepInEx\core"
)
$ErrorActionPreference = 'Stop'
& dotnet msbuild (Join-Path $PSScriptRoot 'ForsakenPowerWheel.csproj') -nologo -target:GeneratePluginVersion
if ($LASTEXITCODE -ne 0) { throw 'Version generation failed.' }
$destination = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force $destination | Out-Null
$managed = Join-Path $GamePath 'valheim_Data\Managed'
$sdk = (& dotnet --list-sdks | Select-Object -Last 1)
if (!$sdk) { throw 'Install a .NET SDK first.' }
$version, $root = $sdk -split ' ', 2
$compiler = Join-Path ($root.Trim('[', ']')) "$version\Roslyn\bincore\csc.dll"
$refs = @('mscorlib.dll','System.dll','System.Core.dll','netstandard.dll','assembly_valheim.dll','assembly_utils.dll','UnityEngine.dll','UnityEngine.CoreModule.dll','UnityEngine.ImageConversionModule.dll','UnityEngine.InputLegacyModule.dll','UnityEngine.UI.dll','Unity.TextMeshPro.dll','UnityEngine.UIModule.dll') |
    ForEach-Object { '/reference:' + (Join-Path $managed $_) }
$compileItemsJson = & dotnet msbuild (Join-Path $PSScriptRoot 'ForsakenPowerWheel.csproj') -nologo -getItem:Compile
if ($LASTEXITCODE -ne 0) { throw 'Could not read project source files.' }
$sources = @(($compileItemsJson -join "`n" | ConvertFrom-Json).Items.Compile | ForEach-Object FullPath)
if (!$sources.Count) { throw 'The project contains no C# source files.' }
$resourceItemsJson = & dotnet msbuild (Join-Path $PSScriptRoot 'ForsakenPowerWheel.csproj') -nologo -getItem:EmbeddedResource
if ($LASTEXITCODE -ne 0) { throw 'Could not read embedded resources.' }
$resources = @(($resourceItemsJson -join "`n" | ConvertFrom-Json).Items.EmbeddedResource | ForEach-Object { '/resource:' + $_.FullPath + ',' + $_.LogicalName })
& dotnet $compiler /nologo /target:library /nostdlib+ /langversion:latest "/out:$destination\ForsakenPowerWheel.dll" $refs "/reference:$BepInExCore\BepInEx.dll" "/reference:$BepInExCore\0Harmony.dll" $resources $sources
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }




& (Join-Path $PSScriptRoot 'manifest.ps1')
