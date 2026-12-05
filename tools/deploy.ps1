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
Set-StrictMode -Version Latest

. (Join-Path $PSScriptRoot "common.ps1")

$projectRoot = Get-StarterProjectRoot
$config = Get-StarterConfig
$metadata = Get-ModMetadata
$packageId = [string]$metadata.ModMetaData.packageId
$version = [string]$metadata.ModMetaData.modVersion
$outputRoot = Resolve-ProjectPath $OutputDirectory
$zipPath = Join-Path $outputRoot "$($config.modFolderName)-v$version.zip"
$extractRoot = Join-Path $outputRoot "deploy-extracted"

function Assert-GameStopped {
    if (Get-Process -Name 'RimWorld*' -ErrorAction SilentlyContinue) {
        throw 'Fermez RimWorld avant de déployer le mod.'
    }
}

Assert-GameStopped
$resolvedOutput = [IO.Path]::GetFullPath($outputRoot).TrimEnd([IO.Path]::DirectorySeparatorChar, [IO.Path]::AltDirectorySeparatorChar)
if ([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($extractRoot)) -ne $resolvedOutput -or
    $config.modFolderName -notmatch '^[A-Za-z0-9_-]+$') {
    throw "Cible temporaire refusée : $extractRoot"
}

$packageArguments = @{
    Configuration = $Configuration
    OutputDirectory = $OutputDirectory
}
if ($RimWorldManagedDir) {
    $packageArguments.RimWorldManagedDir = $RimWorldManagedDir
}
if ($NoBuild) {
    $packageArguments.NoBuild = $true
}

& (Join-Path $PSScriptRoot "package.ps1") @packageArguments | Out-Host

if (-not (Test-Path -LiteralPath $zipPath -PathType Leaf)) {
    throw "Archive de déploiement introuvable : $zipPath"
}

if (Test-Path -LiteralPath $extractRoot) {
    Remove-Item -LiteralPath $extractRoot -Recurse -Force
}
New-Item -ItemType Directory -Path $extractRoot -Force | Out-Null
Expand-Archive -LiteralPath $zipPath -DestinationPath $extractRoot -Force

$extractedMod = Join-Path $extractRoot $config.modFolderName
if (-not (Test-Path -LiteralPath (Join-Path $extractedMod "About/About.xml"))) {
    throw "L'archive ne contient pas la structure de mod attendue."
}

$modsDirectory = Resolve-RimWorldModsDirectory $RimWorldModsDir
$target = [System.IO.Path]::GetFullPath((Join-Path $modsDirectory $config.modFolderName))
$targetParent = [System.IO.Path]::GetDirectoryName($target)
$normalizedModsDirectory = [System.IO.Path]::GetFullPath($modsDirectory).TrimEnd(
    [System.IO.Path]::DirectorySeparatorChar,
    [System.IO.Path]::AltDirectorySeparatorChar)

if ($targetParent.TrimEnd(
        [System.IO.Path]::DirectorySeparatorChar,
        [System.IO.Path]::AltDirectorySeparatorChar) -ne $normalizedModsDirectory) {
    throw "Cible de déploiement refusée : $target"
}

$publishedFileIdBackup = $null
$publishedFileIdHash = $null
# The distributable ZIP omits Workshop identity; local deployments must restore it.
# Use the repository identity for a fresh install or to repair a missing local file.
$repositoryPublishedFileId = Join-Path $projectRoot "About/PublishedFileId.txt"
if (Test-Path -LiteralPath $repositoryPublishedFileId -PathType Leaf) {
    $publishedFileIdBackup = Join-Path $extractRoot "PublishedFileId.txt"
    Copy-Item -LiteralPath $repositoryPublishedFileId -Destination $publishedFileIdBackup
    $publishedFileIdHash = (Get-FileHash -LiteralPath $publishedFileIdBackup -Algorithm SHA256).Hash
}
$backup = $null
$expectedFiles = @(Get-ChildItem -LiteralPath $extractedMod -Recurse -File | ForEach-Object {
    [PSCustomObject]@{
        RelativePath = [IO.Path]::GetRelativePath($extractedMod, $_.FullName)
        Hash = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
    }
})
Assert-GameStopped

if (Test-Path -LiteralPath $target) {
    $existingMetadataPath = Join-Path $target "About/About.xml"
    if (-not (Test-Path -LiteralPath $existingMetadataPath -PathType Leaf)) {
        throw "Le dossier cible existe mais n'est pas un déploiement reconnu de ce mod : $target"
    }

    $existingMetadata = [xml](Get-Content -Raw -LiteralPath $existingMetadataPath)
    if ([string]$existingMetadata.ModMetaData.packageId -ne $packageId) {
        throw "Le packageId du dossier cible ne correspond pas à '$packageId'. Déploiement annulé."
    }

    $publishedFileId = Join-Path $target "About/PublishedFileId.txt"
    if (Test-Path -LiteralPath $publishedFileId -PathType Leaf) {
        $publishedFileIdBackup = Join-Path $extractRoot "PublishedFileId.txt"
        Copy-Item -LiteralPath $publishedFileId -Destination $publishedFileIdBackup
        $publishedFileIdHash = (Get-FileHash -LiteralPath $publishedFileIdBackup -Algorithm SHA256).Hash
    }

    $backupRoot = [IO.Path]::GetFullPath((Join-Path $normalizedModsDirectory "../HeadgearRules-test-backups"))
    New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
    $backup = Join-Path $backupRoot "$($config.modFolderName)-$([DateTime]::UtcNow.ToString('yyyyMMddHHmmssfff'))"
    if ([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($backup)) -ne $backupRoot) {
        throw "Cible de sauvegarde refusée : $backup"
    }
    Move-Item -LiteralPath $target -Destination $backup
}

try {
    Move-Item -LiteralPath $extractedMod -Destination $target

    if ($publishedFileIdBackup) {
        Copy-Item -LiteralPath $publishedFileIdBackup `
            -Destination (Join-Path $target "About/PublishedFileId.txt")
        $installedPublishedFileId = Join-Path $target "About/PublishedFileId.txt"
        if ((Get-FileHash -LiteralPath $installedPublishedFileId -Algorithm SHA256).Hash -ne $publishedFileIdHash) {
            throw 'Vérification du PublishedFileId déployé échouée.'
        }
    }

    foreach ($expectedFile in $expectedFiles) {
        $installedFile = Join-Path $target $expectedFile.RelativePath
        if (-not (Test-Path -LiteralPath $installedFile -PathType Leaf) -or
            (Get-FileHash -LiteralPath $installedFile -Algorithm SHA256).Hash -ne $expectedFile.Hash) {
            throw "Vérification du fichier déployé échouée : $installedFile"
        }
    }
    $actualFiles = @(Get-ChildItem -LiteralPath $target -Recurse -File | Where-Object { $_.Name -ne 'PublishedFileId.txt' })
    if ($actualFiles.Count -ne $expectedFiles.Count) { throw 'Fichiers inattendus dans le déploiement.' }

    if ($backup -and -not $KeepBackup) {
        Remove-Item -LiteralPath $backup -Recurse -Force
        $backup = $null
    }
}
catch {
    if (Test-Path -LiteralPath $target) {
        Remove-Item -LiteralPath $target -Recurse -Force
    }
    if ($backup -and (Test-Path -LiteralPath $backup)) {
        Move-Item -LiteralPath $backup -Destination $target
    }
    throw
}
finally {
    if (Test-Path -LiteralPath $extractRoot) {
        Remove-Item -LiteralPath $extractRoot -Recurse -Force
    }
}

Write-Host "Mod déployé depuis le ZIP vers : $target"
Write-Host "Vérification SHA-256 réussie : $($expectedFiles.Count) fichiers."
if ($backup) {
    Write-Host "Sauvegarde conservée : $backup"
}
