param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$RimWorldManagedDir
)

$ErrorActionPreference = "Stop"
& (Join-Path $PSScriptRoot "tools/build.ps1") @PSBoundParameters
