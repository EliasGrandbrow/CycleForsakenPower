param([switch]$Check)
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot '../scripts/format.ps1') -RepositoryRoot $PSScriptRoot -Check:$Check
