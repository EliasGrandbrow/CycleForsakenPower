param([switch]$Check)
$ErrorActionPreference = 'Stop'
# Keep the formatter and its cache inside the project; preserve the caller's environment.
$previousPackages = $env:NUGET_PACKAGES
$previousCliHome = $env:DOTNET_CLI_HOME
try {
    $env:NUGET_PACKAGES = Join-Path $PSScriptRoot '.build/tool-packages'
    $env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.build/tool-home'
    Push-Location $PSScriptRoot
    try {
        $restoreArgs = @('tool', 'restore')
        $toolFeed = Join-Path $PSScriptRoot '.build/feed'
        if (Test-Path $toolFeed) { $restoreArgs += @('--add-source', $toolFeed) }
        & dotnet @restoreArgs
        if ($LASTEXITCODE -ne 0) { throw 'CSharpier restore failed.' }
        $command = if ($Check) { 'check' } else { 'format' }
        $toolArgs = @('csharpier', $command, '.')
        if (!$Check) { $toolArgs += '--no-cache' }
        & dotnet @toolArgs
        if ($LASTEXITCODE -ne 0) { throw 'CSharpier formatting check failed.' }
    } finally { Pop-Location }
} finally {
    $env:NUGET_PACKAGES = $previousPackages
    $env:DOTNET_CLI_HOME = $previousCliHome
}
