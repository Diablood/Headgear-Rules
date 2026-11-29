param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [string]$RimWorldManagedDir
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

. (Join-Path $PSScriptRoot "common.ps1")

$config = Get-StarterConfig
$projectPath = Resolve-ProjectPath $config.project
$managedDirectory = Resolve-RimWorldManagedDirectory $RimWorldManagedDir

Write-Host "Compilation de $($config.modFolderName) ($Configuration)"
Write-Host "Assemblies RimWorld : $managedDirectory"

& dotnet build $projectPath `
    --configuration $Configuration `
    --no-incremental `
    "-p:RimWorldManagedDir=$managedDirectory"

if ($LASTEXITCODE -ne 0) {
    throw "La compilation a échoué avec le code $LASTEXITCODE."
}

$assemblyPath = Join-Path (Get-StarterProjectRoot) "$($config.gameVersion)/Assemblies/$($config.modFolderName).dll"
if (-not (Test-Path -LiteralPath $assemblyPath -PathType Leaf)) {
    throw "La compilation n'a pas produit l'assembly attendue : $assemblyPath"
}

Write-Host "DLL générée : $assemblyPath"
