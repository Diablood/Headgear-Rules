param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$RimWorldManagedDir,
    [string]$RimWorldModsDir,
    [string]$OutputDirectory = "artifacts",
    [switch]$NoBuild,
    [switch]$KeepBackup
)

$ErrorActionPreference = "Stop"
& (Join-Path $PSScriptRoot "tools/deploy.ps1") @PSBoundParameters
