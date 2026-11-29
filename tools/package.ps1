param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [string]$RimWorldManagedDir,
    [string]$OutputDirectory = "artifacts",
    [switch]$NoBuild,
    [switch]$KeepStaging
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

. (Join-Path $PSScriptRoot "common.ps1")

$projectRoot = Get-StarterProjectRoot
$config = Get-StarterConfig
$metadata = Get-ModMetadata
$version = [string]$metadata.ModMetaData.modVersion
$outputRoot = Resolve-ProjectPath $OutputDirectory
$stagingRoot = Join-Path $outputRoot "staging"
$stagedMod = Join-Path $stagingRoot $config.modFolderName
$zipPath = Join-Path $outputRoot "$($config.modFolderName)-v$version.zip"

# Resolve cleanup targets before any recursive removal.
$resolvedOutput = [IO.Path]::GetFullPath($outputRoot).TrimEnd([IO.Path]::DirectorySeparatorChar, [IO.Path]::AltDirectorySeparatorChar)
$resolvedStaging = [IO.Path]::GetFullPath($stagingRoot)
if ([IO.Path]::GetDirectoryName($resolvedStaging) -ne $resolvedOutput -or
    $config.modFolderName -notmatch '^[A-Za-z0-9_-]+$') {
    throw "Cible de staging refusée : $stagingRoot"
}

if (-not $NoBuild) {
    & (Join-Path $PSScriptRoot "build.ps1") `
        -Configuration $Configuration `
        -RimWorldManagedDir $RimWorldManagedDir
}

& (Join-Path $PSScriptRoot "validate.ps1") -RequireAssembly

New-Item -ItemType Directory -Path $outputRoot -Force | Out-Null
if (Test-Path -LiteralPath $stagingRoot) {
    Remove-Item -LiteralPath $stagingRoot -Recurse -Force
}

New-Item -ItemType Directory -Path $stagedMod -Force | Out-Null

foreach ($directory in @("About", $config.gameVersion, "Languages", "Textures")) {
    $source = Join-Path $projectRoot $directory
    if (Test-Path -LiteralPath $source -PathType Container) {
        Copy-Item -LiteralPath $source -Destination $stagedMod -Recurse
    }
}

foreach ($file in @("README.md", "CHANGELOG.md", "LICENSE")) {
    $source = Join-Path $projectRoot $file
    if (Test-Path -LiteralPath $source -PathType Leaf) {
        Copy-Item -LiteralPath $source -Destination $stagedMod
    }
}

# Garder l'archive d'exécution propre et indépendante d'un item Workshop existant.
Get-ChildItem -LiteralPath $stagedMod -Recurse -File |
    Where-Object {
        $_.Name -eq "PublishedFileId.txt" -or
        $_.Extension -in @(".pdb", ".disabled") -or
        ($_.Extension -eq ".md" -and $_.DirectoryName -ne $stagedMod)
    } |
    Remove-Item -Force

if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

Compress-Archive -LiteralPath $stagedMod -DestinationPath $zipPath -CompressionLevel Optimal

if (-not $KeepStaging) {
    Remove-Item -LiteralPath $stagingRoot -Recurse -Force
}

Write-Host "Archive générée : $zipPath"
Write-Output $zipPath
