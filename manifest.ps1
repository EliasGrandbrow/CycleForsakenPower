$ErrorActionPreference = 'Stop'
$projectPath = Join-Path $PSScriptRoot 'ForsakenPowerWheel.csproj'
[xml]$project = Get-Content -LiteralPath $projectPath -Raw
$version = [string]$project.Project.PropertyGroup.Version
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Expected a major.minor.patch project version.' }
$manifestPath = Join-Path $PSScriptRoot 'manifest.json'
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
$manifest.version_number = $version
$json = ($manifest | ConvertTo-Json -Depth 4) + [Environment]::NewLine
[IO.File]::WriteAllText($manifestPath, $json, (New-Object System.Text.UTF8Encoding($false)))
