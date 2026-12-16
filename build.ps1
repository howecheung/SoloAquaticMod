param(
    [string]$GameManagedDir = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $root
try {
    $buildArgs = @("build", "-c", "Release")
    if ($GameManagedDir) {
        $buildArgs += "/p:GameManagedDir=$GameManagedDir"
    }
    & dotnet @buildArgs
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build failed with exit code $LASTEXITCODE"
    }

    $dist = Join-Path $root "dist\SoloAquaticMod"
    if (Test-Path $dist) {
        Remove-Item $dist -Recurse -Force
    }
    New-Item -ItemType Directory -Path $dist | Out-Null

    Copy-Item (Join-Path $root "bin\SoloAquaticMod.dll") $dist -Force
    Copy-Item (Join-Path $root "lib\PLib.dll") $dist -Force
    Get-ChildItem (Join-Path $root "mod") -Force |
        Where-Object { $_.Name -ne "config.json" } |
        Copy-Item -Destination $dist -Recurse -Force

    Write-Host ""
    Write-Host "Runtime package ready: $dist"
    Write-Host "Copy this folder to:  %USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Local\SoloAquaticMod"
}
finally {
    Pop-Location
}
