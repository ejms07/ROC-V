# ROC-V Trainer - Build and Package Script
# Version: 2.1.0
# Author: Ernesto J. Martinez-Santiago

param(
    [string]$Version = "2.1.0",
    [string]$OutputPath = "C:\ROC_Distribution",
    [ValidateSet("x64", "x86", "Both")]
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   ROC-V Trainer Build & Package" -ForegroundColor Cyan
Write-Host "   Version: $Version" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get project directory
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $projectDir

# Create output directory
Write-Host "[1/5] Creating output directory..." -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path $OutputPath | Out-Null
Write-Host "      Output: $OutputPath" -ForegroundColor Green
Write-Host ""

# Function to build and package
function Build-And-Package {
    param([string]$Arch)
    
    Write-Host "[2/5] Building for $Arch..." -ForegroundColor Yellow
    
    # Clean previous builds
    if (Test-Path "bin\Release\$Arch") {
        Remove-Item "bin\Release\$Arch" -Recurse -Force
    }
    
    # Build
    $buildOutput = "bin\Release\$Arch\"
    msbuild ROC.csproj /p:Configuration=Release /p:Platform=$Arch /p:OutputPath=$buildOutput /p:Version=$Version /v:minimal
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "      Build failed!" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "      Build successful!" -ForegroundColor Green
    Write-Host ""
    
    # Create distribution folder
    Write-Host "[3/5] Preparing distribution folder..." -ForegroundColor Yellow
    $distFolder = "$OutputPath\ROC-V_Trainer_v${Version}_${Arch}"
    
    if (Test-Path $distFolder) {
        Remove-Item $distFolder -Recurse -Force
    }
    
    New-Item -ItemType Directory -Force -Path $distFolder | Out-Null
    
    # Copy application files
    Write-Host "      Copying application files..." -ForegroundColor Gray
    Copy-Item "$buildOutput\ROC.exe" -Destination $distFolder
    Copy-Item "$buildOutput\*.dll" -Destination $distFolder -ErrorAction SilentlyContinue
    Copy-Item "$buildOutput\ROC.exe.config" -Destination $distFolder -ErrorAction SilentlyContinue
    
    # Copy documentation
    Write-Host "      Copying documentation..." -ForegroundColor Gray
    $docs = @(
        "README.md",
        "ADMIN_QUICK_REFERENCE.md",
        "DEPLOYMENT_CHECKLIST.md",
        "ABOUT_FEATURE.md",
        "IMAGE_PATH_FIX.md"
    )
    
    foreach ($doc in $docs) {
        if (Test-Path $doc) {
            Copy-Item $doc -Destination $distFolder
        }
    }
    
    # Create installation instructions
    Write-Host "      Creating installation instructions..." -ForegroundColor Gray
    
    $installInstructions = @"
===================================
ROC-V TRAINER v$Version - INSTALLATION
===================================

SYSTEM REQUIREMENTS:
- Windows 10 or Windows 11 ($Arch)
- .NET Framework 4.8 or higher
- 100 MB free disk space
- Administrator access (for first-time setup)

INSTALLATION STEPS:

1. INSTALL .NET FRAMEWORK 4.8 (if not already installed)
   Download: https://dotnet.microsoft.com/download/dotnet-framework/net48

2. EXTRACT FILES
   Extract all files to a folder (e.g., C:\Program Files\ROC-V Trainer)

3. RUN APPLICATION
   Double-click ROC.exe

4. FIRST-TIME ADMIN SETUP
   - Click "ADMIN SECTION"
   - Login: admin / admin123
   - CHANGE PASSWORD IMMEDIATELY
   - Add vehicle images via "Manage Vehicles & Images"

DEFAULT CREDENTIALS:
Username: admin
Password: admin123
** CHANGE AFTER FIRST LOGIN **

DATA STORAGE:
Application data: %APPDATA%\ROC_Trainer\

SUPPORT:
Contact your training administrator for assistance.

BUILD INFO:
Version: $Version
Platform: $Arch
Build Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
"@
    
    $installInstructions | Out-File -FilePath "$distFolder\INSTALLATION.txt" -Encoding UTF8
    
    # Create launcher batch file
    $batchContent = @"
@echo off
title ROC-V Trainer v$Version

REM Check .NET Framework 4.8
reg query "HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release | find "528040" > nul
if %errorlevel% neq 0 (
    echo ERROR: .NET Framework 4.8 or higher is required!
    echo Download: https://dotnet.microsoft.com/download/dotnet-framework/net48
    echo.
    pause
    exit /b 1
)

REM Launch application
start "" "ROC.exe"
exit
"@
    
    $batchContent | Out-File -FilePath "$distFolder\Launch_ROC-V.bat" -Encoding ASCII
    
    Write-Host "      Distribution folder ready!" -ForegroundColor Green
    Write-Host ""
    
    # Create ZIP archive
    Write-Host "[4/5] Creating ZIP archive..." -ForegroundColor Yellow
    $zipFile = "$OutputPath\ROC-V_Trainer_v${Version}_${Arch}.zip"
    
    if (Test-Path $zipFile) {
        Remove-Item $zipFile -Force
    }
    
    Compress-Archive -Path "$distFolder\*" -DestinationPath $zipFile -CompressionLevel Optimal
    
    # Get file size
    $zipSize = (Get-Item $zipFile).Length / 1MB
    Write-Host "      ZIP created: $(Split-Path $zipFile -Leaf)" -ForegroundColor Green
    Write-Host "      Size: $([math]::Round($zipSize, 2)) MB" -ForegroundColor Green
    Write-Host ""
    
    # Generate checksum
    Write-Host "[5/5] Generating checksum..." -ForegroundColor Yellow
    $hash = Get-FileHash $zipFile -Algorithm SHA256
    $checksumFile = "$OutputPath\ROC-V_Trainer_v${Version}_${Arch}_SHA256.txt"
    
    $checksumContent = @"
ROC-V Trainer v$Version - SHA-256 Checksum
============================================

File: $(Split-Path $zipFile -Leaf)
Size: $([math]::Round($zipSize, 2)) MB
Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
Platform: $Arch

SHA-256:
$($hash.Hash)

VERIFICATION:
To verify the download, run:
Get-FileHash "$(Split-Path $zipFile -Leaf)" -Algorithm SHA256

The hash should match the value above.
"@
    
    $checksumContent | Out-File -FilePath $checksumFile -Encoding UTF8
    Write-Host "      Checksum: $($hash.Hash.Substring(0, 16))..." -ForegroundColor Green
    Write-Host ""
}

# Build for selected platform(s)
if ($Platform -eq "Both") {
    Build-And-Package "x64"
    Build-And-Package "x86"
} else {
    Build-And-Package $Platform
}

# Summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "   BUILD COMPLETE!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Output location:" -ForegroundColor Green
Write-Host "  $OutputPath" -ForegroundColor White
Write-Host ""
Write-Host "Files created:" -ForegroundColor Green

Get-ChildItem $OutputPath -Filter "ROC-V_Trainer_v${Version}*" | ForEach-Object {
    $size = if ($_.PSIsContainer) { "Folder" } else { "$([math]::Round($_.Length / 1MB, 2)) MB" }
    Write-Host "  - $($_.Name) ($size)" -ForegroundColor White
}

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Test the executable on target machines" -ForegroundColor Gray
Write-Host "  2. Verify .NET Framework 4.8 is installed" -ForegroundColor Gray
Write-Host "  3. Distribute ZIP file and checksum" -ForegroundColor Gray
Write-Host "  4. Provide INSTALLATION.txt to users" -ForegroundColor Gray
Write-Host ""
