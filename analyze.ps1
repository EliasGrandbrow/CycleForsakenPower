param([switch]$Check)
$ErrorActionPreference = 'Stop'
$cache = Join-Path $PSScriptRoot '.build'
New-Item -ItemType Directory -Force $cache | Out-Null
$config = Join-Path $cache 'Analysis.NuGet.config'
$feed = Join-Path $cache 'feed'
$localSource = if (Test-Path $feed) {
    "<add key='LocalCache' value='$([System.Security.SecurityElement]::Escape($feed))' />"
} else { '' }
"<configuration><packageSources><clear />$localSource<add key='nuget.org' value='https://api.nuget.org/v3/index.json' /></packageSources></configuration>" | Set-Content $config
foreach ($relative in @('CycleForsakenPower.csproj')) {
    $project = Join-Path $PSScriptRoot $relative
    & dotnet restore $project --configfile $config -p:NuGetAudit=false
    if ($LASTEXITCODE -ne 0) { throw "Restore failed: $relative" }
    $analysisArgs = @('format', 'style', $project, '--no-restore', '--severity', 'warn',
        '--diagnostics', 'IDE0005', 'IDE0011', 'IDE0022', 'IDE0066', 'IDE0072', 'IDE0010', 'IDE1006',
        'IDE0090', 'IDE0017', 'IDE0028', 'IDE0037', 'IDE0047', 'IDE0048', 'IDE0370')
    if ($Check) { $analysisArgs += '--verify-no-changes' }
    & dotnet @analysisArgs
    if ($LASTEXITCODE -ne 0) { throw "Code-style check failed: $relative" }
}
