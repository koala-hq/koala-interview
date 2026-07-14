$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

$requiredMajor = 8

$hasSdk = $false
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $hasSdk = (dotnet --list-sdks 2>$null) -match "^$requiredMajor\."
}

if (-not $hasSdk) {
    Write-Host ".NET $requiredMajor SDK not found. Installing a local copy into .\.dotnet (no admin rights needed)..."

    $installDir = Join-Path $PSScriptRoot ".dotnet"
    $installScript = Join-Path ([IO.Path]::GetTempPath()) "dotnet-install.ps1"

    Invoke-WebRequest -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile $installScript
    & $installScript -Channel "$requiredMajor.0" -InstallDir $installDir
    Remove-Item $installScript

    $env:DOTNET_ROOT = $installDir
    $env:PATH = "$installDir;$env:PATH"
}

Write-Host "Starting the app..."
dotnet run
