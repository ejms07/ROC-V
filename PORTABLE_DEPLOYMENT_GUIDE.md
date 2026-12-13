# Portable Deployment Configuration - Complete ?

## ?? Overview

The ROC-V Trainer is now configured for **fully portable deployment**. All data, dependencies, and images are stored within the application folder, making it easy to copy to any location or computer.

---

## ?? Portable Folder Structure

After building/publishing, your application folder will look like this:

```
ROC-V/
??? ROC-V.exe                          # Main executable
??? ROC-V.ico                          # Application icon
??? README.md                          # Documentation
??? LICENSE.txt                        # License information
??? Microsoft.Data.Sqlite.dll          # SQLite library
??? SQLitePCLRaw.*.dll                # SQLite dependencies
??? *.dll                              # Other runtime dependencies
?
??? Data/                              # Database and data files
?   ??? rocv.db                        # SQLite database (auto-created)
?   ??? admin.txt                      # Backup/migration (optional)
?   ??? students.txt                   # Backup/migration (optional)
?   ??? units.txt                      # Backup/migration (optional)
?   ??? vehicles.txt                   # Backup/migration (optional)
?   ??? results.txt                    # Backup/migration (optional)
?
??? Images/                            # Vehicle images folder
    ??? Vehicles/                      # Suggested subfolder
        ??? M1_Abrams_Daylight.jpg
        ??? M1_Abrams_Thermal.jpg
        ??? M1_Abrams_NightVision.jpg
        ??? T72_Daylight.jpg
        ??? ...
```

---

## ?? Deployment Steps

### Option 1: Copy Entire Folder

1. **Build the application:**
   ```powershell
   dotnet build -c Release
   ```

2. **Navigate to output folder:**
   ```
   C:\Users\Ernst\source\repos\ROC\bin\Release\net8.0-windows\
   ```

3. **Copy the entire folder** to your desired location:
   - USB drive
   - Network share
   - Different computer
   - External hard drive

4. **Run `ROC-V.exe`** from the new location - it just works!

### Option 2: Publish for Distribution

For cleaner distribution without debug files:

```powershell
# Publish with runtime included (self-contained)
dotnet publish -c Release -r win-x64 --self-contained true

# OR publish framework-dependent (smaller, requires .NET 8 installed)
dotnet publish -c Release -r win-x64 --self-contained false
```

Published files will be in:
```
bin\Release\net8.0-windows\win-x64\publish\
```

---

## ?? What's Included

### Automatic Folder Creation

The application automatically creates these folders on first run:
- **`Data/`** - For database and data files
- **`Images/`** - Root folder for images
- **`Images/Vehicles/`** - Suggested location for vehicle images

### Automatic File Creation

On first run, the application automatically creates:
- **`Data/rocv.db`** - SQLite database with all tables and indexes
- Default admin account (username: `admin`, password: `admin123`)
- Default vehicle entries (without images)

---

## ??? Managing Images

### Recommended Structure

Store vehicle images in organized subfolders:

```
Images/
??? Vehicles/
    ??? Friendly/
    ?   ??? M1_Abrams/
    ?   ?   ??? Daylight.jpg
    ?   ?   ??? Thermal.jpg
    ?   ?   ??? NightVision.jpg
    ?   ??? M2_Bradley/
    ?   ?   ??? Daylight.jpg
    ?   ?   ??? Thermal.jpg
    ?   ??? ...
    ??? Enemy/
        ??? T72/
        ?   ??? Daylight.jpg
        ?   ??? Thermal.jpg
        ?   ??? NightVision.jpg
        ??? ...
```

### Adding Images

**Via Application (Recommended):**
1. Login as admin
2. Go to "Manage Vehicles & Images"
3. Select a vehicle
4. Click "Upload Image" for each sight type
5. Browse to your image files

**Manual Method:**
1. Copy image files to `Images/Vehicles/` folder
2. Login as admin
3. Go to "Manage Vehicles & Images"
4. For each vehicle, browse and select the images

### Image Requirements

- **Formats:** JPG, PNG, BMP, GIF
- **Size:** Recommended under 2 MB per image
- **Resolution:** 800x600 or higher recommended
- **Naming:** Use descriptive names (e.g., `M1_Abrams_Daylight.jpg`)

### Using Relative Paths

When uploading images through the admin interface, the application stores paths relative to the Images folder. This ensures portability.

**Example stored path:**
```
Vehicles\M1_Abrams\Daylight.jpg
```

Instead of:
```
C:\ROC-V\Images\Vehicles\M1_Abrams\Daylight.jpg
```

---

## ?? Migration from Old Version

If you're upgrading from the non-portable version (using %APPDATA%):

### Automatic Migration

The new portable version will attempt to migrate data automatically:

1. Place old text files in the `Data/` folder:
   - `admin.txt`
   - `students.txt`
   - `units.txt`
   - `vehicles.txt`
   - `results.txt`

2. Run the application - it will automatically import all data into the new database

### Manual Migration

If automatic migration doesn't work:

1. **Export from old version:**
   - Locate `%APPDATA%\ROC_Trainer\`
   - Copy all `.txt` files

2. **Import to new version:**
   - Copy files to `[App Folder]\Data\`
   - Delete `rocv.db` if it exists
   - Run application to trigger migration

3. **Copy images:**
   - Copy all image files to `[App Folder]\Images\Vehicles\`
   - Update image paths in Vehicle Management

---

## ?? Backup and Restore

### Backing Up

**Complete Backup (Recommended):**
```
Copy the entire application folder to backup location
```

**Data Only:**
```
Copy the Data/ folder to backup location
```

### Restoring

**Complete Restore:**
```
Copy entire folder back to desired location
Run ROC-V.exe
```

**Data Only:**
```
Copy Data/ folder back
Run ROC-V.exe
```

---

## ?? Network Deployment

### Shared Network Drive

1. Copy application folder to network share
2. Set folder permissions (Read/Write for users)
3. Users run `ROC-V.exe` directly from network

**Network Path Example:**
```
\\SERVER\Share\ROC-V\ROC-V.exe
```

### Individual Installations

For better performance, copy to each computer:

1. Copy entire `ROC-V/` folder to each computer
2. Each installation maintains its own database
3. Periodically sync Data folders for centralized management

---

## ?? Multi-User Scenarios

### Scenario 1: Single Computer, Multiple Students

**Setup:**
- One installation on computer
- All students use same database
- Each student logs in with their name

**Pros:**
- ? Centralized data
- ? Easy to manage
- ? All results in one place

### Scenario 2: Multiple Computers, Shared Network Database

**Setup:**
- Copy application to network share
- All computers run from same location
- Single shared database

**Pros:**
- ? Centralized data
- ? Real-time updates

**Cons:**
- ?? Requires network connectivity
- ?? Possible performance issues with many users

### Scenario 3: Multiple Computers, Individual Databases

**Setup:**
- Copy application to each computer
- Each has its own Data folder
- Periodically merge databases

**Pros:**
- ? Best performance
- ? Works offline
- ? No network issues

**Cons:**
- ?? Data must be manually merged

---

## ?? Database Management

### Location

Database is always in:
```
[Application Folder]\Data\rocv.db
```

### Viewing/Editing Database

Use **DB Browser for SQLite**:

1. Download: https://sqlitebrowser.org/
2. Install and open
3. Open: `[App Folder]\Data\rocv.db`
4. View/edit tables, run queries

### Database Portability

The database is **fully portable**:
- SQLite database is a single file
- No dependencies on Windows paths
- No registry entries
- Copy `rocv.db` to any location with the app

---

## ?? Configuration

### Changing Data Location (Advanced)

If you need to store data elsewhere, edit these files:

**DatabaseManager.cs:**
```csharp
// Change this line:
string appDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
string dataDirectory = Path.Combine(appDirectory, "Data");

// To (example):
string dataDirectory = @"C:\CustomPath\Data";
```

**DataManager.cs:**
```csharp
// Change this line:
string appDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
_dataDirectory = Path.Combine(appDirectory, "Data");

// To (example):
_dataDirectory = @"C:\CustomPath\Data";
```

Then rebuild the application.

---

## ?? Performance Optimization

### For USB Drives

1. Use USB 3.0+ drive
2. Format as NTFS (not FAT32)
3. Store images on same drive
4. Use compressed images (under 1 MB)

### For Network Shares

1. Use wired network (not WiFi)
2. Ensure good network speed (100 Mbps+)
3. Consider local caching of images
4. Limit concurrent users

### For Individual Computers

1. Install on local drive (not network)
2. Use SSD if available
3. Keep images in same folder structure
4. Regular disk cleanup

---

## ? Deployment Checklist

### Pre-Deployment

- [ ] Build in Release mode
- [ ] Test application thoroughly
- [ ] Verify all dependencies included
- [ ] Check database initializes correctly
- [ ] Confirm folders auto-create

### Initial Setup

- [ ] Copy application to target location
- [ ] Create `Data/` folder (or let app create it)
- [ ] Create `Images/Vehicles/` folder structure
- [ ] Copy vehicle images to Images folder
- [ ] Run application once to initialize database

### Admin Configuration

- [ ] Login as admin (admin/admin123)
- [ ] Change admin password
- [ ] Create units
- [ ] Assign vehicles to units
- [ ] Add students
- [ ] Assign students to units
- [ ] Upload vehicle images
- [ ] Test Pre-Test with sample data

### User Testing

- [ ] Test student login
- [ ] Verify units display correctly
- [ ] Check images load properly
- [ ] Test Pre-Test flow
- [ ] Test Training flow
- [ ] Test Post-Test flow
- [ ] Verify progress tracking
- [ ] Test reports generation

---

## ?? Troubleshooting

### "Cannot find database file"

**Solution:**
- Verify `Data/` folder exists
- Check application has write permissions
- Run as Administrator once to create folders

### "Images not displaying"

**Solution:**
- Check images are in `Images/Vehicles/` folder
- Verify image paths in Vehicle Management
- Use relative paths, not absolute paths
- Ensure image files are valid

### "Database is locked"

**Solution:**
- Close all instances of the application
- Close DB Browser if open
- Check file isn't marked read-only
- Verify folder permissions

### Application won't start from USB

**Solution:**
- Check USB drive file system (use NTFS)
- Verify .NET 8 Runtime installed on target PC
- Run as Administrator
- Copy to local drive first, then test

---

## ?? System Requirements

### Target Computer Requirements

**Minimum:**
- Windows 10 or later (64-bit)
- .NET 8 Runtime (if framework-dependent)
- 2 GB RAM
- 500 MB free disk space
- Display: 1024x768 or higher

**Recommended:**
- Windows 11 (64-bit)
- .NET 8 Runtime
- 4 GB RAM
- 2 GB free disk space (for images)
- Display: 1920x1080 or higher
- SSD storage

### For Self-Contained Deployment

No .NET Runtime required - all dependencies included!

---

## ?? Distribution Package

### Creating a Distribution Package

1. **Build Release:**
   ```powershell
   dotnet publish -c Release -r win-x64 --self-contained true
   ```

2. **Copy publish folder:**
   ```
   bin\Release\net8.0-windows\win-x64\publish\
   ```

3. **Add to package:**
   - All files from publish folder
   - Empty `Images/Vehicles/` folder
   - `README.md`
   - `LICENSE.txt`
   - Setup instructions

4. **Compress:**
   - ZIP the entire folder
   - Name: `ROC-V-v2.0-Portable.zip`

### Distribution Methods

**Option 1: ZIP File**
```
ROC-V-v2.0-Portable.zip
??? Extract to any location
??? Run ROC-V.exe
```

**Option 2: Installer**
- Use Inno Setup or WiX
- Install to `C:\Program Files\ROC-V\`
- Create desktop shortcut

**Option 3: USB Drive**
- Pre-install on USB drives
- Distribute to users
- Includes sample data and images

---

## ?? Benefits of Portable Deployment

### For Users

? **No Installation Required**
- Just copy and run
- No admin rights needed
- No registry changes

? **Easy Backup**
- Copy entire folder
- Restore from backup
- Move to new computer

? **Portable**
- Run from USB drive
- Use on any computer
- Take your data anywhere

### For Administrators

? **Easy Deployment**
- Copy to network share
- Push to multiple computers
- No GPO or MSI needed

? **Version Control**
- Keep multiple versions
- Easy to rollback
- Side-by-side installations

? **Centralized or Distributed**
- Choose deployment model
- Mix and match
- Flexible architecture

---

## ?? Additional Resources

### Folder Structure Reference

```
ROC-V/                              # Application root
?
??? ROC-V.exe                       # Main executable
??? *.dll                           # Dependencies
??? README.md                       # Documentation
??? LICENSE.txt                     # License
?
??? Data/                           # Data folder (auto-created)
?   ??? rocv.db                     # Database (auto-created)
?
??? Images/                         # Images folder (auto-created)
    ??? Vehicles/                   # Vehicle images (create manually or via app)
        ??? Friendly/               # Optional: organize by type
        ??? Enemy/                  # Optional: organize by type
```

### Quick Start Commands

**Build:**
```powershell
dotnet build -c Release
```

**Publish (Framework-Dependent):**
```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

**Publish (Self-Contained):**
```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

**Test Locally:**
```powershell
cd bin\Release\net8.0-windows
.\ROC-V.exe
```

---

## ? Summary

Your ROC-V Trainer is now **fully portable**!

**Key Changes:**
- ? Database stored in application folder
- ? Data folder created automatically
- ? Images folder structure created
- ? All dependencies included
- ? No registry or AppData dependencies
- ? Copy entire folder to deploy

**Deployment:**
```
Copy ROC-V folder ? Run ROC-V.exe ? Done!
```

**Everything stays together - database, images, dependencies - for true portability! ??**

---

**Date:** December 9, 2025  
**Version:** 2.0 - Portable Edition  
**Status:** ? Complete and Ready for Deployment  
