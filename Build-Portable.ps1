# ROC-V Trainer - Portable Build Script
# Creates portable, self-contained folders for deployment
# Author: Ernesto J. Martinez-Santiago

param(
    [string]$Version = "2.1.0",
    [string]$OutputPath = "C:\ROC_Portable"
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  ROC-V Trainer - Portable Build" -ForegroundColor Cyan
Write-Host "  Version: $Version" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

# Create output directory
Write-Host "[INFO] Creating output directory..." -ForegroundColor Yellow
if (Test-Path $OutputPath) {
    Write-Host "       Cleaning existing directory..." -ForegroundColor Gray
    Remove-Item "$OutputPath\*" -Recurse -Force -ErrorAction SilentlyContinue
}
New-Item -ItemType Directory -Force -Path $OutputPath | Out-Null
Write-Host "       Output: $OutputPath" -ForegroundColor Green
Write-Host ""

# Function to create portable folder
function Create-PortableFolder {
    param(
        [string]$Platform,
        [string]$DisplayName
    )
    
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "  Building $DisplayName" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host ""
    
    Write-Host "[1/6] Cleaning previous build..." -ForegroundColor Yellow
    if (Test-Path "bin\Release\$Platform") {
        Remove-Item "bin\Release\$Platform" -Recurse -Force
    }
    Write-Host "      Done!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[2/6] Building Release for $Platform..." -ForegroundColor Yellow
    $buildOutput = "bin\Release\$Platform\"
    
    # Build the project
    $buildResult = msbuild ROC.csproj /p:Configuration=Release /p:Platform=$Platform /p:OutputPath=$buildOutput /p:Version=$Version /v:minimal /nologo
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "      Build FAILED!" -ForegroundColor Red
        return $null
    }
    
    Write-Host "      Build successful!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[3/6] Creating portable folder structure..." -ForegroundColor Yellow
    $portableFolder = "$OutputPath\ROC-V_Trainer_v${Version}_${Platform}_Portable"
    New-Item -ItemType Directory -Force -Path $portableFolder | Out-Null
    New-Item -ItemType Directory -Force -Path "$portableFolder\Docs" | Out-Null
    New-Item -ItemType Directory -Force -Path "$portableFolder\Data" | Out-Null
    Write-Host "      Folder created: $portableFolder" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[4/6] Copying application files..." -ForegroundColor Yellow
    
    # Copy executable
    Copy-Item "$buildOutput\ROC.exe" -Destination $portableFolder -ErrorAction Stop
    Write-Host "      - ROC.exe" -ForegroundColor Gray
    
    # Copy all DLLs
    Get-ChildItem "$buildOutput\*.dll" -ErrorAction SilentlyContinue | ForEach-Object {
        Copy-Item $_.FullName -Destination $portableFolder
        Write-Host "      - $($_.Name)" -ForegroundColor Gray
    }
    
    # Copy config file
    if (Test-Path "$buildOutput\ROC.exe.config") {
        Copy-Item "$buildOutput\ROC.exe.config" -Destination $portableFolder
        Write-Host "      - ROC.exe.config" -ForegroundColor Gray
    }
    
    Write-Host "      Application files copied!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[5/6] Copying documentation..." -ForegroundColor Yellow
    
    $docs = @(
        "README.md",
        "ADMIN_QUICK_REFERENCE.md",
        "DEPLOYMENT_CHECKLIST.md",
        "ABOUT_FEATURE.md",
        "IMAGE_PATH_FIX.md",
        "PUBLISHING_GUIDE.md",
        "QUICK_DEPLOY.md"
    )
    
    foreach ($doc in $docs) {
        if (Test-Path $doc) {
            Copy-Item $doc -Destination "$portableFolder\Docs\"
            Write-Host "      - $doc" -ForegroundColor Gray
        }
    }
    
    Write-Host "      Documentation copied!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "[6/6] Creating portable launcher and info files..." -ForegroundColor Yellow
    
    # Create launcher batch file
    $launcherContent = @"
@echo off
setlocal enabledelayedexpansion

:: ROC-V Trainer v$Version - Portable Launcher
:: Platform: $Platform

title ROC-V Trainer v$Version

echo.
echo ========================================
echo   ROC-V Trainer v$Version
echo   Platform: $Platform
echo ========================================
echo.

:: Check .NET Framework 4.8
echo [Checking] .NET Framework 4.8...
reg query "HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release 2>nul | find "528040" >nul

if %errorlevel% equ 0 (
    echo [OK] .NET Framework 4.8 or higher is installed
    echo.
) else (
    echo [ERROR] .NET Framework 4.8 or higher is required!
    echo.
    echo Please download and install from:
    echo https://dotnet.microsoft.com/download/dotnet-framework/net48
    echo.
    pause
    exit /b 1
)

:: Set data directory to portable location
set ROCV_DATA_DIR=%~dp0Data
if not exist "%ROCV_DATA_DIR%" mkdir "%ROCV_DATA_DIR%"

echo [Starting] ROC-V Trainer...
echo [Data Dir] %ROCV_DATA_DIR%
echo.

:: Launch application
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
    
    $launcherContent | Out-File -FilePath "$portableFolder\Start_ROC-V.bat" -Encoding ASCII
    Write-Host "      - Start_ROC-V.bat" -ForegroundColor Gray
    
    # Create README for portable version
    $portableReadme = @"
================================================================================
              ROC-V TRAINER v$Version - PORTABLE EDITION
                           Platform: $Platform
================================================================================

ABOUT THIS PORTABLE VERSION
----------------------------
This is a portable, self-contained version of ROC-V Trainer that includes all
necessary dependencies. It can be run from any location (USB drive, network
share, or local folder) without installation.

SYSTEM REQUIREMENTS
-------------------
- Windows 10 (64-bit) or Windows 11
- .NET Framework 4.8 or higher (must be installed on the system)
- 100 MB free space (plus space for vehicle images)
- Write permissions to the folder (for data storage)

RUNNING THE APPLICATION
-----------------------
1. Ensure .NET Framework 4.8 is installed on the target computer
   Download: https://dotnet.microsoft.com/download/dotnet-framework/net48

2. Double-click "Start_ROC-V.bat" to launch the application

3. First-time admin setup:
   - Click "ADMIN SECTION"
   - Login with: admin / admin123
   - IMMEDIATELY change the password
   - Add vehicle images via "Manage Vehicles & Images"

PORTABLE DATA STORAGE
---------------------
All application data (students, tests, vehicles) is stored in the "Data"
subfolder within this portable folder:

    Data/
    ??? admin.txt          (admin credentials)
    ??? students.txt       (student records)
    ??? results.txt        (test results)
    ??? vehicles.txt       (vehicle database with image paths)

This allows you to:
- Run from USB drives
- Keep data with the application
- Easily backup by copying the entire folder
- Move between computers while keeping all data

ALTERNATIVE: SYSTEM DATA STORAGE
---------------------------------
If you prefer to use the system's AppData folder (like the installed version),
simply run ROC.exe directly instead of using Start_ROC-V.bat.

Data will be stored in: %APPDATA%\ROC_Trainer\

FOLDER CONTENTS
---------------
ROC.exe                  - Main application
*.dll                    - Required libraries
ROC.exe.config           - Configuration file
Start_ROC-V.bat          - Portable launcher (recommended)
README_PORTABLE.txt      - This file
Data/                    - Portable data storage folder
Docs/                    - Documentation files

DEFAULT CREDENTIALS
-------------------
Admin Username: admin
Admin Password: admin123

?? CHANGE PASSWORD IMMEDIATELY AFTER FIRST LOGIN!

DOCUMENTATION
-------------
Complete documentation is available in the "Docs" folder:
- README.md - Complete user guide
- ADMIN_QUICK_REFERENCE.md - Quick reference for administrators
- DEPLOYMENT_CHECKLIST.md - Deployment guide
- And more...

SECURITY NOTES
--------------
For sensitive deployments:
1. Change admin password immediately
2. Restrict folder access permissions
3. Use encrypted storage devices for USB deployment
4. Follow unit security protocols for vehicle images

TROUBLESHOOTING
---------------
Issue: "Application won't start"
Solution: 
  - Verify .NET Framework 4.8 is installed
  - Check that you have write permissions to the folder
  - Try running Start_ROC-V.bat as Administrator

Issue: "Data not saving"
Solution:
  - Ensure write permissions to the Data folder
  - Check available disk space
  - Verify no antivirus blocking

Issue: "Images not displaying"
Solution:
  - Check image file paths in vehicle settings
  - Verify image files are accessible
  - Use absolute paths or relative paths from application folder

DEPLOYMENT OPTIONS
------------------
1. USB Drive: Copy entire folder to USB drive
2. Network Share: Place on accessible network location
3. Local Installation: Copy to C:\Program Files\ROC-V Trainer
4. Multi-Computer: Copy to multiple computers for offline use

BACKUP RECOMMENDATIONS
----------------------
To backup your data:
1. Copy the entire portable folder
2. Or just copy the "Data" subfolder
3. Store in secure location
4. Test restore periodically

BUILD INFORMATION
-----------------
Version: $Version
Platform: $Platform
Build Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
Build Type: Portable Self-Contained
Framework: .NET Framework 4.8

SUPPORT
-------
For technical support:
- Contact your training administrator
- Refer to documentation in Docs folder
- Check README.md for detailed information

================================================================================
                    Ready to Train - Good Luck!
================================================================================
"@
    
    $portableReadme | Out-File -FilePath "$portableFolder\README_PORTABLE.txt" -Encoding UTF8
    Write-Host "      - README_PORTABLE.txt" -ForegroundColor Gray
    
    # Create data directory readme
    $dataReadme = @"
ROC-V Trainer - Data Folder
============================

This folder contains all application data for the portable version.

Files that will be created here:
- admin.txt          Admin credentials (encrypted)
- students.txt       Student records
- results.txt        Test results and scores
- vehicles.txt       Vehicle database with image paths

You can backup this entire folder to preserve all data.

Do not manually edit these files unless you know what you're doing.
"@
    
    $dataReadme | Out-File -FilePath "$portableFolder\Data\README.txt" -Encoding UTF8
    Write-Host "      - Data\README.txt" -ForegroundColor Gray
    
    Write-Host "      Info files created!" -ForegroundColor Green
    Write-Host ""
    
    # Get folder size
    $folderSize = (Get-ChildItem $portableFolder -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
    
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  $DisplayName BUILD COMPLETE!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Location: $portableFolder" -ForegroundColor Cyan
    Write-Host "Size: $([math]::Round($folderSize, 2)) MB" -ForegroundColor Cyan
    Write-Host ""
    
    return $portableFolder
}

# Build AMD64 (x64) version
Write-Host ""
$amd64Path = Create-PortableFolder -Platform "x64" -DisplayName "AMD64 (x64)"

# Create ARM64 information file (since it's not supported)
Write-Host ""
Write-Host "========================================" -ForegroundColor Yellow
Write-Host "  ARM64 Platform Notice" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
Write-Host ""
Write-Host "[INFO] .NET Framework 4.8 does NOT support ARM64" -ForegroundColor Yellow
Write-Host "       Creating information file instead..." -ForegroundColor Yellow
Write-Host ""

$arm64InfoFolder = "$OutputPath\ROC-V_Trainer_v${Version}_ARM64_INFO"
New-Item -ItemType Directory -Force -Path $arm64InfoFolder | Out-Null

$arm64Notice = @"
================================================================================
          ROC-V TRAINER v$Version - ARM64 NOT SUPPORTED
================================================================================

IMPORTANT NOTICE
----------------
This application is built with .NET Framework 4.8, which does NOT support
ARM64 architecture (Windows on ARM devices like Surface Pro X).

.NET Framework 4.8 only supports:
  ? Windows x64 (AMD64) - 64-bit Intel/AMD processors
  ? Windows x86 - 32-bit Intel/AMD processors
  ? Windows ARM64 - NOT SUPPORTED

AFFECTED DEVICES
----------------
Windows on ARM devices that cannot run this application:
- Microsoft Surface Pro X
- Microsoft Surface Pro 9 (5G/ARM version)
- Lenovo ThinkPad X13s
- HP Elite Folio
- Dell Latitude 7320 Detachable
- Other Windows on ARM devices

WORKAROUND OPTIONS
------------------
1. RUN x64 VERSION VIA EMULATION
   Windows on ARM includes x64 emulation. You can run the x64 version,
   but performance may be reduced.
   
   Location: $(Split-Path $amd64Path -Leaf)

2. USE x86 VERSION VIA EMULATION
   x86 emulation on ARM has better compatibility but may be slower.
   (Would need to be built separately)

3. REMOTE DESKTOP
   Use Remote Desktop to connect to a x64 Windows machine running
   the application.

4. MIGRATE TO .NET 6+ (FUTURE VERSION)
   To add native ARM64 support, the application would need to be
   migrated to .NET 6, .NET 7, or .NET 8, which all support ARM64.

MIGRATION TO .NET 6+ FOR ARM64 SUPPORT
---------------------------------------
If ARM64 support is required, the application can be migrated to
.NET 6 Windows Forms, which supports:
  ? Windows x64
  ? Windows x86  
  ? Windows ARM64

Migration effort would include:
1. Create new .NET 6 Windows Forms project
2. Port all code from .NET Framework 4.8
3. Update NuGet packages
4. Test thoroughly on all platforms
5. Publish with ARM64 runtime

After migration, you could publish with:
    dotnet publish -r win-arm64 --self-contained true

TECHNICAL DETAILS
-----------------
Current Framework: .NET Framework 4.8
Target OS: Windows only
Supported Architectures: x86, x64
Unsupported Architectures: ARM64, ARM

.NET Framework Limitations:
- Windows-only
- Cannot target ARM processors
- Cannot run on Linux or macOS

Alternative Frameworks with ARM64 Support:
- .NET Core 3.1 (LTS until Dec 2022 - outdated)
- .NET 5 (outdated)
- .NET 6 (LTS until Nov 2024)
- .NET 7 (until May 2024)
- .NET 8 (LTS until Nov 2026) - Recommended

RECOMMENDATIONS
---------------
For Immediate Use:
  Run the x64 version via Windows on ARM emulation

For Future Versions:
  Consider migrating to .NET 6+ for native ARM64 support and
  better performance on ARM devices

Contact your development team if ARM64 support is required.

BUILD INFORMATION
-----------------
Version: $Version
Build Date: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
Framework: .NET Framework 4.8
ARM64 Support: Not Available

================================================================================
"@

$arm64Notice | Out-File -FilePath "$arm64InfoFolder\ARM64_NOT_SUPPORTED.txt" -Encoding UTF8

# Copy x64 version for reference
Write-Host "[INFO] Copying x64 version for ARM emulation reference..." -ForegroundColor Gray
Copy-Item $amd64Path "$arm64InfoFolder\Use_x64_Version_With_Emulation" -Recurse

Write-Host "[INFO] ARM64 information file created" -ForegroundColor Green
Write-Host ""

# Final summary
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  BUILD SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Output Directory:" -ForegroundColor Green
Write-Host "  $OutputPath" -ForegroundColor White
Write-Host ""

Write-Host "Created Folders:" -ForegroundColor Green
Write-Host ""

if ($amd64Path) {
    Write-Host "1. AMD64 (x64) - FULLY FUNCTIONAL ?" -ForegroundColor Green
    Write-Host "   Path: $amd64Path" -ForegroundColor Cyan
    Write-Host "   Launcher: Start_ROC-V.bat" -ForegroundColor Gray
    Write-Host "   Data: Portable (stored in Data subfolder)" -ForegroundColor Gray
    $size = (Get-ChildItem $amd64Path -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
    Write-Host "   Size: $([math]::Round($size, 2)) MB" -ForegroundColor Gray
    Write-Host ""
}

Write-Host "2. ARM64 - INFORMATION ONLY ??" -ForegroundColor Yellow
Write-Host "   Path: $arm64InfoFolder" -ForegroundColor Cyan
Write-Host "   Status: .NET Framework 4.8 does not support ARM64" -ForegroundColor Gray
Write-Host "   Alternative: Use x64 version with Windows ARM emulation" -ForegroundColor Gray
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "NEXT STEPS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Test AMD64 portable folder:" -ForegroundColor White
Write-Host "   - Navigate to: $amd64Path" -ForegroundColor Gray
Write-Host "   - Run: Start_ROC-V.bat" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Distribute AMD64 folder:" -ForegroundColor White
Write-Host "   - Copy entire folder to USB/Network/Target location" -ForegroundColor Gray
Write-Host "   - Ensure .NET Framework 4.8 is on target machine" -ForegroundColor Gray
Write-Host ""
Write-Host "3. For ARM64 devices:" -ForegroundColor White
Write-Host "   - Use x64 version with Windows ARM emulation" -ForegroundColor Gray
Write-Host "   - Or consider migrating to .NET 6+ for native support" -ForegroundColor Gray
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Return paths
Write-Host "PORTABLE FOLDER PATHS:" -ForegroundColor Green
Write-Host ""
Write-Host "AMD64:" -ForegroundColor Cyan
Write-Host $amd64Path -ForegroundColor White
Write-Host ""
Write-Host "ARM64 Info:" -ForegroundColor Cyan
Write-Host $arm64InfoFolder -ForegroundColor White
Write-Host ""
