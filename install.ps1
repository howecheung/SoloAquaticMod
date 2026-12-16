param(
    [string]$Destination = "$env:USERPROFILE\Documents\Klei\OxygenNotIncluded\mods\Local\SoloAquaticMod"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$source = Join-Path $root "dist\SoloAquaticMod"
if (-not (Test-Path $source)) {
    throw "Run build.ps1 first; dist\SoloAquaticMod is missing."
}

New-Item -ItemType Directory -Path $Destination -Force | Out-Null
Get-ChildItem $source -Force | Copy-Item -Destination $Destination -Recurse -Force

Write-Host "Installed to: $Destination"
Write-Host "Enable '单星球（可定制）' in the game's Mods screen before starting a new colony."
