<# 
  BUILD SCRIPT FOR WINDOWS USER
  ==============================
  1. Run PowerShell as Administrator
  2. Paste this entire script and press Enter
  3. It will clone, build, and tell you where the DLL is
  4. Send the DLL back to the requester
#>

Write-Host "=== AutoBot Build Script ===" -ForegroundColor Cyan

# Check prerequisites
if (-not (Get-Command git)) { Write-Error "Git not installed. Install from git-scm.com"; exit 1 }
if (-not (Get-Command dotnet)) { Write-Error ".NET 10 SDK not installed. Install from dotnet.microsoft.com"; exit 1 }

# Verify XIV Launcher + Dalamud exists
$dalamudPath = "$env:APPDATA\xivlauncher\addon\Hooks\dev"
if (-not (Test-Path "$dalamudPath\Dalamud.dll")) {
    Write-Error "Dalamud.dll not found at $dalamudPath"
    Write-Host "Ensure XIV Launcher is installed with Dalamud enabled and has been run at least once."
    exit 1
}

Write-Host "Prerequisites OK. Building..." -ForegroundColor Green

# Clone repo (replace with actual URL)
$repoUrl = "https://github.com/YOUR_USERNAME/YOUR_REPO.git"
$buildDir = "AutoBot-Build-$(Get-Random)"

Write-Host "Cloning repository..."
git clone $repoUrl $buildDir
cd $buildDir

# Build
Write-Host "Building AutoBot..."
dotnet build src/AutoBot/AutoBot.csproj -c Release

# Verify output
$dllPath = "src/AutoBot/bin/Release/AutoBot.dll"
if (Test-Path $dllPath) {
    $fullPath = Resolve-Path $dllPath
    Write-Host "SUCCESS! DLL built at:" -ForegroundColor Green
    Write-Host $fullPath -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Send this file to the requester: $fullPath" -ForegroundColor Cyan
} else {
    Write-Error "Build failed - DLL not found"
    exit 1
}