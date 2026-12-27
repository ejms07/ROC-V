# ROC-V Trainer - .NET 8 Build Script for All Platforms
# Builds self-contained, single-file executables for AMD64, ARM64, and x86

param(
    [string]$Version = "2.1.0",
    [string]$OutputPath = "C:\ROC_NET8_Portable",
    [ValidateSet("All", "AMD64", "ARM64", "x86")]
    [string]$Platform = "All"
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  ROC-V Trainer - .NET 8 Build" -ForegroundColor Cyan
Write-Host "  Version: $Version" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET 8 SDK is installed
Write-Host "[Checking] .NET 8 SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "   ? .NET SDK $dotnetVersion installed" -ForegroundColor Green
    
    # Check if it's .NET 8
    if (-not $dotnetVersion.StartsWith("8.")) {
        Write-Host "   ??  Warning: .NET 8 SDK not found. Found version: $dotnetVersion" -ForegroundColor Yellow
        Write-Host "   Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
        $continue = Read-Host "Continue anyway? (y/n)"
        if ($continue -ne "y") {
            exit 1
        }
    }
} catch {
    Write-Host "   ? .NET SDK not found!" -ForegroundColor Red
    Write-Host "   Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Red
    exit 1
}
Write-Host ""

# Get project directory
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $projectDir

# Check if project file exists
if (-not (Test-Path "ROC.NET8.csproj")) {
    Write-Host "? ROC.NET8.csproj not found!" -ForegroundColor Red
    Write-Host "Please ensure you're in the correct directory." -ForegroundColor Red
    exit 1
}

# Create output directory
Write-Host "[Creating] Output directory..." -ForegroundColor Yellow
if (Test-Path $OutputPath) {
    Write-Host "   Cleaning existing directory..." -ForegroundColor Gray
    Remove-Item "$OutputPath\*" -Recurse -Force -ErrorAction SilentlyContinue
}
New-Item -ItemType Directory -Force -Path $OutputPath | Out-Null
Write-Host "   ? Output: $OutputPath" -ForegroundColor Green
Write-Host ""

# Function to build for a specific platform
function Build-Platform {
    param(
        [string]$Runtime,
        [string]$DisplayName
    )
    
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "  Building $DisplayName" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host ""
    
    $outputFolder = "$OutputPath\ROC-V_NET8_v${Version}_${Runtime}"
    
    Write-Host "[1/3] Publishing $DisplayName..." -ForegroundColor Yellow
    Write-Host "   Runtime: $Runtime" -ForegroundColor Gray
    Write-Host "   Output: $outputFolder" -ForegroundColor Gray
    Write-Host ""
    
    # Publish
    dotnet publish ROC.NET8.csproj `
        --configuration Release `
        --runtime $Runtime `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:PublishReadyToRun=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:Version=$Version `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        --output $outputFolder `
        --nologo
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "   ? Build failed!" -ForegroundColor Red
        return $false
    }
    
    Write-Host "   ? Build successful!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[2/3] Adding documentation..." -ForegroundColor Yellow
    
    # Create Docs folder
    $docsFolder = "$outputFolder\Docs"
    New-Item -ItemType Directory -Force -Path $docsFolder | Out-Null
    
    # Copy documentation
    $docs = @(
        "README.md",
        "ADMIN_QUICK_REFERENCE.md",
        "DEPLOYMENT_CHECKLIST.md",
        "ABOUT_FEATURE.md",
        "IMAGE_PATH_FIX.md",
        "NET8_MIGRATION_GUIDE.md"
    )
    
    foreach ($doc in $docs) {
        if (Test-Path $doc) {
            Copy-Item $doc -Destination $docsFolder -ErrorAction SilentlyContinue
            Write-Host "   - $doc" -ForegroundColor Gray
        }
    }
    
    Write-Host "   ? Documentation copied!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[3/3] Creating launcher and info..." -ForegroundColor Yellow
    
    # Create launcher batch file
    $launcherContent = @"
@echo off
title ROC-V Trainer v$Version (.NET 8)

echo.
echo ========================================
echo   ROC-V Trainer v$Version
echo   Platform: $Runtime
echo   .NET Version: 8.0
echo ========================================
echo.
echo [Starting] ROC-V Trainer...
echo.

start "" "%~dp0ROC.exe"

if %errorlevel% neq 0 (
    echo.
    echo [ERROR] Failed to start application!
    echo.
    pause
    exit /b 1
)

exit
"@
    
    $launcherContent | Out-File -FilePath "$outputFolder\Start_ROC-V.bat" -Encoding ASCII
    Write-Host "   - Start_ROC-V.bat" -ForegroundColor Gray
    
    # Create README
    $readmeContent = @"
================================================================================
              ROC-V TRAINER v$Version - .NET 8 EDITION
                           Platform: $Runtime
================================================================================

ABOUT THIS VERSION
------------------
This is a self-contained .NET 8 version that includes all necessary dependencies.
No .NET installation required!

FEATURES
--------
? Self-Contained - No .NET installation needed
? Single File - Everything in one executable
? Native Performance - Optimized for $Runtime
? ARM64 Support - Runs natively on Windows on ARM (if ARM64 build)
? Modern .NET 8 - Latest features and performance

SYSTEM REQUIREMENTS
-------------------
- Windows 10 or later (64-bit for x64/ARM64)
- 100 MB free space (plus space for images)
- Write permissions to folder for data storage

NO .NET INSTALLATION REQUIRED!

RUNNING THE APPLICATION
-----------------------
1. Double-click "Start_ROC-V.bat" or "ROC.exe"
2. First-time admin setup:
   - Click "ADMIN SECTION"
   - Login: admin / admin123
   - CHANGE PASSWORD IMMEDIATELY
   - Add vehicle images

DATA STORAGE
------------
Application data is stored in: %APPDATA%\ROC_Trainer\

Files:
- admin.txt          Admin credentials (encrypted)
- students.txt       Student records
- results.txt        Test results
- vehicles.txt       Vehicle database

DEFAULT CREDENTIALS
-------------------
Username: admin
Password: admin123

?? CHANGE IMMEDIATELY AFTER FIRST LOGIN!

DOCUMENTATION
-------------
Complete documentation available in Docs folder:
- README.md
- ADMIN_QUICK_REFERENCE.md
- NET8_MIGRATION_GUIDE.md

BUILD INFORMATION
-----------------
Version: $Version
Platform: $Runtime
.NET Version: 8.0
Build Type: Self-Contained Single File
Build Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")

ADVANTAGES OVER .NET FRAMEWORK VERSION
---------------------------------------
? No .NET Framework installation required
? Runs on ARM64 devices (if ARM64 build)
? Better performance and faster startup
? Modern .NET 8 features
? Single-file deployment

SUPPORT
-------
For technical support, contact your training administrator.

================================================================================
"@
    
    $readmeContent | Out-File -FilePath "$outputFolder\README_NET8.txt" -Encoding UTF8
    Write-Host "   - README_NET8.txt" -ForegroundColor Gray
    
    Write-Host "   ? Info files created!" -ForegroundColor Green
    Write-Host ""
    
    # Get folder size
    $folderSize = (Get-ChildItem $outputFolder -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
    
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  $DisplayName BUILD COMPLETE!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Location: $outputFolder" -ForegroundColor Cyan
    Write-Host "Size: $([math]::Round($folderSize, 2)) MB" -ForegroundColor Cyan
    Write-Host ""
    
    return $true
}

# Build for selected platform(s)
$successCount = 0
$totalCount = 0

if ($Platform -eq "All" -or $Platform -eq "AMD64") {
    $totalCount++
    if (Build-Platform -Runtime "win-x64" -DisplayName "AMD64 (x64)") {
        $successCount++
    }
}

if ($Platform -eq "All" -or $Platform -eq "ARM64") {
    $totalCount++
    if (Build-Platform -Runtime "win-arm64" -DisplayName "ARM64") {
        $successCount++
    }
}

if ($Platform -eq "All" -or $Platform -eq "x86") {
    $totalCount++
    if (Build-Platform -Runtime "win-x86" -DisplayName "x86 (32-bit)") {
        $successCount++
    }
}

# Final summary
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  BUILD SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Successful builds: $successCount / $totalCount" -ForegroundColor $(if ($successCount -eq $totalCount) { "Green" } else { "Yellow" })
Write-Host ""

Write-Host "Output Directory:" -ForegroundColor Green
Write-Host "  $OutputPath" -ForegroundColor White
Write-Host ""

if (Test-Path $OutputPath) {
    Write-Host "Created Folders:" -ForegroundColor Green
    Write-Host ""
    
    Get-ChildItem $OutputPath -Directory | ForEach-Object {
        $size = (Get-ChildItem $_.FullName -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
        $runtime = if ($_.Name -match "win-x64") { "AMD64 (x64)" } 
                   elseif ($_.Name -match "win-arm64") { "ARM64" }
                   elseif ($_.Name -match "win-x86") { "x86 (32-bit)" }
                   else { "Unknown" }
        
        Write-Host "  $runtime" -ForegroundColor Cyan
        Write-Host "    Path: $($_.FullName)" -ForegroundColor Gray
        Write-Host "    Size: $([math]::Round($size, 2)) MB" -ForegroundColor Gray
        Write-Host "    Launcher: Start_ROC-V.bat" -ForegroundColor Gray
        Write-Host ""
    }
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "NEXT STEPS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Test each platform:" -ForegroundColor White
Write-Host "   - Navigate to output folder" -ForegroundColor Gray
Write-Host "   - Run Start_ROC-V.bat or ROC.exe" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Distribute:" -ForegroundColor White
Write-Host "   - Copy entire folder to target location" -ForegroundColor Gray
Write-Host "   - NO .NET installation required!" -ForegroundColor Gray
Write-Host "   - Self-contained and ready to run" -ForegroundColor Gray
Write-Host ""
Write-Host "3. For ARM64 devices:" -ForegroundColor White
Write-Host "   - Use win-arm64 build for native performance" -ForegroundColor Gray
Write-Host "   - Surface Pro X, ARM-based tablets, etc." -ForegroundColor Gray
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

if ($successCount -eq $totalCount) {
    Write-Host "? ALL BUILDS SUCCESSFUL!" -ForegroundColor Green
} else {
    Write-Host "??  SOME BUILDS FAILED" -ForegroundColor Yellow
}

Write-Host ""
