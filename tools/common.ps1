Set-StrictMode -Version Latest

$script:StarterProjectRoot = [System.IO.Path]::GetFullPath(
    (Join-Path $PSScriptRoot ".."))

function Get-StarterProjectRoot {
    return $script:StarterProjectRoot
}

function Get-StarterConfig {
    $configPath = Join-Path $script:StarterProjectRoot "build.config.json"
    return Get-Content -Raw -LiteralPath $configPath | ConvertFrom-Json
}

function Get-ModMetadata {
    $metadataPath = Join-Path $script:StarterProjectRoot "About/About.xml"
    return [xml](Get-Content -Raw -LiteralPath $metadataPath)
}

function Resolve-RimWorldManagedDirectory {
    param([string]$ExplicitPath)

    $candidates = [System.Collections.Generic.List[string]]::new()

    if ($ExplicitPath) {
        $candidates.Add($ExplicitPath)
    }

    if ($env:RIMWORLD_MANAGED_DIR) {
        $candidates.Add($env:RIMWORLD_MANAGED_DIR)
    }

    $candidates.Add("D:/SteamLibrary/steamapps/common/RimWorld")
    $candidates.Add("C:/Program Files (x86)/Steam/steamapps/common/RimWorld")
    $candidates.Add("C:/Program Files/Steam/steamapps/common/RimWorld")

    $userProfile = [Environment]::GetFolderPath("UserProfile")
    if ($userProfile) {
        $candidates.Add((Join-Path $userProfile ".steam/steam/steamapps/common/RimWorld"))
        $candidates.Add((Join-Path $userProfile "Library/Application Support/Steam/steamapps/common/RimWorld"))
    }

    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath (Join-Path $candidate "Assembly-CSharp.dll"))) {
            return [System.IO.Path]::GetFullPath($candidate)
        }
    }

    throw "RimWorld n'a pas été trouvé. Passez -RimWorldManagedDir ou définissez RIMWORLD_MANAGED_DIR."
}

function Resolve-RimWorldModsDirectory {
    param([string]$ExplicitPath)

    $candidates = [System.Collections.Generic.List[string]]::new()

    if ($ExplicitPath) {
        $candidates.Add($ExplicitPath)
    }

    if ($env:RIMWORLD_MODS_DIR) {
        $candidates.Add($env:RIMWORLD_MODS_DIR)
    }

    $candidates.Add("D:/SteamLibrary/steamapps/common/RimWorld/Mods")
    $candidates.Add("C:/Program Files (x86)/Steam/steamapps/common/RimWorld/Mods")
    $candidates.Add("C:/Program Files/Steam/steamapps/common/RimWorld/Mods")

    $userProfile = [Environment]::GetFolderPath("UserProfile")
    if ($userProfile) {
        $candidates.Add((Join-Path $userProfile ".steam/steam/steamapps/common/RimWorld/Mods"))
        $candidates.Add((Join-Path $userProfile "Library/Application Support/Steam/steamapps/common/RimWorld/RimWorldMac.app/Mods"))
    }

    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate -PathType Container)) {
            return [System.IO.Path]::GetFullPath($candidate)
        }
    }

    throw "Le dossier Mods de RimWorld n'a pas été trouvé. Passez -RimWorldModsDir ou définissez RIMWORLD_MODS_DIR."
}

function Resolve-ProjectPath {
    param([Parameter(Mandatory)][string]$Path)

    if ([System.IO.Path]::IsPathRooted($Path)) {
        return [System.IO.Path]::GetFullPath($Path)
    }

    return [System.IO.Path]::GetFullPath((Join-Path $script:StarterProjectRoot $Path))
}
