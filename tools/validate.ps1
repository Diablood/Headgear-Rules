param(
    [switch]$RequireAssembly,
    [string]$ExpectedVersion
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

. (Join-Path $PSScriptRoot "common.ps1")

$projectRoot = Get-StarterProjectRoot
$config = Get-StarterConfig
$errors = [System.Collections.Generic.List[string]]::new()
$mod = $null

function Add-ValidationError {
    param([Parameter(Mandatory)][string]$Message)
    $errors.Add($Message)
}

$xmlFiles = Get-ChildItem -LiteralPath $projectRoot -Recurse -File -Filter "*.xml" |
    Where-Object {
        $_.FullName -notmatch "[\\/](Source|Tests)[\\/].*[\\/](obj|bin)[\\/]" -and
        $_.FullName -notmatch "[\\/](artifacts|\.work)[\\/]"
    }

foreach ($xmlFile in $xmlFiles) {
    try {
        [void][xml](Get-Content -Raw -LiteralPath $xmlFile.FullName)
    }
    catch {
        Add-ValidationError "XML invalide : $($xmlFile.FullName) ($($_.Exception.Message))"
    }
}

try {
    $metadata = Get-ModMetadata
    $mod = $metadata.ModMetaData

    foreach ($requiredField in @("name", "author", "packageId", "modVersion", "description")) {
        if (-not $mod.$requiredField) {
            Add-ValidationError "About/About.xml : le champ '$requiredField' est obligatoire."
        }
    }

    if ($mod.packageId -notmatch "^[a-z0-9]+([.][a-z0-9]+)+$") {
        Add-ValidationError "Le packageId doit être en minuscules et utiliser une notation DNS inversée."
    }

    if ($mod.supportedVersions.li -notcontains $config.gameVersion) {
        Add-ValidationError "La version RimWorld $($config.gameVersion) doit figurer dans supportedVersions."
    }

    if ($ExpectedVersion) {
        $normalizedExpectedVersion = $ExpectedVersion.TrimStart("v")
        if ([string]$mod.modVersion -ne $normalizedExpectedVersion) {
            Add-ValidationError "Le tag/version attendu '$normalizedExpectedVersion' ne correspond pas à modVersion '$($mod.modVersion)'."
        }
    }
}
catch {
    Add-ValidationError "Impossible de lire About/About.xml : $($_.Exception.Message)"
}

$iconPath = Join-Path $projectRoot "About/ModIcon.png"
$previewPath = Join-Path $projectRoot 'About/Preview.png'
$workshopIdPath = Join-Path $projectRoot 'About/PublishedFileId.txt'
if (-not (Test-Path -LiteralPath $workshopIdPath -PathType Leaf) -or
    (Get-Content -Raw -LiteralPath $workshopIdPath).Trim() -ne [string]$config.workshopId) {
    Add-ValidationError 'PublishedFileId doit correspondre au workshopId du projet.'
}
if (-not (Test-Path -LiteralPath $previewPath -PathType Leaf)) {
    Add-ValidationError 'About/Preview.png est manquant.'
} else {
    $previewBytes = [IO.File]::ReadAllBytes($previewPath)
    if ($previewBytes.Length -ge 1000000) {
        Add-ValidationError 'About/Preview.png doit rester sous 1 000 000 octets.'
    }
    if ($previewBytes.Length -lt 8 -or (Compare-Object @(137,80,78,71,13,10,26,10) $previewBytes[0..7])) {
        Add-ValidationError 'About/Preview.png doit etre un PNG valide.'
    }
}
if (-not (Test-Path -LiteralPath $iconPath -PathType Leaf)) {
    Add-ValidationError "About/ModIcon.png est manquant."
}
else {
    $iconBytes = [System.IO.File]::ReadAllBytes($iconPath)
    $pngSignature = @(137, 80, 78, 71, 13, 10, 26, 10)
    if ($iconBytes.Length -lt 8 -or (Compare-Object $pngSignature $iconBytes[0..7])) {
        Add-ValidationError "About/ModIcon.png n'est pas un PNG valide."
    }
}

$projectPath = Resolve-ProjectPath $config.project
if (-not (Test-Path -LiteralPath $projectPath -PathType Leaf)) {
    Add-ValidationError "Projet C# introuvable : $projectPath"
}
else {
    $projectXml = [xml](Get-Content -Raw -LiteralPath $projectPath)
    $targetFrameworkNode = $projectXml.SelectSingleNode("/Project/PropertyGroup/TargetFramework")
    $projectVersionNode = $projectXml.SelectSingleNode("/Project/PropertyGroup/Version")
    $targetFramework = if ($targetFrameworkNode) { $targetFrameworkNode.InnerText } else { $null }
    $projectVersion = if ($projectVersionNode) { $projectVersionNode.InnerText } else { $null }

    if ($targetFramework -ne "net10.0") {
        Add-ValidationError "Le projet C# doit cibler net10.0 pour RimWorld 1.7."
    }

    if ($mod -and $projectVersion -ne [string]$mod.modVersion) {
        Add-ValidationError "La version du projet C# '$projectVersion' diffère de modVersion '$($mod.modVersion)'."
    }
}

if ($RequireAssembly) {
    $assemblyPath = Join-Path $projectRoot "$($config.gameVersion)/Assemblies/$($config.modFolderName).dll"
    if (-not (Test-Path -LiteralPath $assemblyPath -PathType Leaf)) {
        Add-ValidationError "DLL manquante : lancez ./build.ps1 avant le packaging."
    }
}

$english = [xml](Get-Content -Raw (Join-Path $projectRoot 'Languages/English/Keyed/HeadgearRules.xml'))
$french = [xml](Get-Content -Raw (Join-Path $projectRoot 'Languages/French/Keyed/HeadgearRules.xml'))
$englishKeys = @($english.LanguageData.ChildNodes | Where-Object NodeType -eq 'Element' | ForEach-Object Name)
$frenchKeys = @($french.LanguageData.ChildNodes | Where-Object NodeType -eq 'Element' | ForEach-Object Name)
if (Compare-Object $englishKeys $frenchKeys) {
    Add-ValidationError 'Les clés de traduction English/French diffèrent.'
}
foreach ($keys in @($englishKeys, $frenchKeys)) {
    if ($keys.Count -ne @($keys | Select-Object -Unique).Count) {
        Add-ValidationError 'Clés de traduction dupliquées.'
    }
}
foreach ($state in @('Bed', 'Drafted', 'Normal')) {
    if ($englishKeys -notcontains "HR_State_$state") { Add-ValidationError "Traduction de la situation $state manquante." }
}
$sourceText = (Get-ChildItem (Join-Path $projectRoot 'Source/HeadgearRules') -Filter '*.cs' | ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"
foreach ($match in [regex]::Matches($sourceText, '"(HR_[A-Za-z0-9_]+)"')) {
    $key = $match.Groups[1].Value
    if ($key.EndsWith('_')) { continue }
    if ($englishKeys -notcontains $key) { Add-ValidationError "Traduction manquante : $key" }
}
if ($mod -and $mod.modDependencies.li.packageId -notcontains 'brrainz.harmony') {
    Add-ValidationError 'La dépendance Harmony est manquante.'
}

if ($errors.Count -gt 0) {
    foreach ($validationError in $errors) {
        Write-Error $validationError
    }

    throw "Validation échouée avec $($errors.Count) erreur(s)."
}

Write-Host "Validation réussie : $($xmlFiles.Count) fichiers XML, métadonnées, icône, preview et projet C#."
