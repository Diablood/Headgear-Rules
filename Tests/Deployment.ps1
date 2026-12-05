param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# Exercise the real deploy script only inside an isolated workspace directory.
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$testRoot = Join-Path $projectRoot ".work/deployment-tests/$([Guid]::NewGuid().ToString('N'))"
$modsRoot = Join-Path $testRoot 'Mods'
$outputRoot = Join-Path $testRoot 'package'
$target = Join-Path $modsRoot 'HeadgearRules'
$installedId = Join-Path $target 'About/PublishedFileId.txt'
$repositoryId = Join-Path $projectRoot 'About/PublishedFileId.txt'
$expectedId = [IO.File]::ReadAllText($repositoryId)
$deploy = Join-Path $projectRoot 'tools/deploy.ps1'
New-Item -ItemType Directory -Path $modsRoot -Force | Out-Null

function Deploy-TestCopy {
    & $deploy -NoBuild -KeepBackup -RimWorldModsDir $modsRoot -OutputDirectory $outputRoot | Out-Host
}

function Assert-Identity([string]$Expected, [string]$Scenario) {
    if (-not (Test-Path -LiteralPath $installedId -PathType Leaf) -or
        [IO.File]::ReadAllText($installedId) -cne $Expected) {
        throw "Identité Workshop incorrecte : $Scenario"
    }
}

Deploy-TestCopy
Assert-Identity $expectedId 'Installation neuve depuis le dépôt'

# An installed identity takes priority over the repository fallback.
$existingId = "1234567890`r`n"
[IO.File]::WriteAllText($installedId, $existingId)
Deploy-TestCopy
Assert-Identity $existingId 'Identifiant installé préservé exactement'

# Emulate the reported missing-file case without touching the real Mods folder.
Remove-Item -LiteralPath $installedId
Deploy-TestCopy
Assert-Identity $expectedId 'Identifiant absent restauré depuis le dépôt'

Add-Type -AssemblyName System.IO.Compression.FileSystem
$zipPath = Get-ChildItem -LiteralPath $outputRoot -Filter '*.zip' | Select-Object -ExpandProperty FullName
$archive = [IO.Compression.ZipFile]::OpenRead($zipPath)
try {
    if (@($archive.Entries | Where-Object { $_.FullName -like '*/About/PublishedFileId.txt' }).Count -ne 0) {
        throw "Le ZIP de distribution ne doit pas embarquer l'identité Workshop."
    }
}
finally { $archive.Dispose() }

Write-Host 'Déploiement : installation neuve, identité existante, identité absente et ZIP vérifiés.'
Write-Host "Fichiers de test conservés dans : $testRoot"
