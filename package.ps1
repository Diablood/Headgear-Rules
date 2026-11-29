param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$RimWorldManagedDir,
    [string]$OutputDirectory = "artifacts",
    [switch]$NoBuild,
    [switch]$KeepStaging
)

$ErrorActionPreference = "Stop"
& (Join-Path $PSScriptRoot "tools/package.ps1") @PSBoundParameters
