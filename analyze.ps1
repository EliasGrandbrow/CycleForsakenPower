param([switch]$Check)
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot '../scripts/analyze.ps1') -RepositoryRoot $PSScriptRoot -Check:$Check
