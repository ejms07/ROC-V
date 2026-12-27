# ROC-V Trainer - Portable Edition Quick Start

## ?? Installation (No Installation Required!)

1. **Extract** the ZIP file to any location:
   - USB drive
   - Desktop
   - Network share
   - External drive

2. **Run** `ROC-V.exe`

That's it! The application is ready to use.

---

## ?? What You'll See

After first run, these folders are created automatically:

```
ROC-V/
??? ROC-V.exe          ? Double-click to run
??? Data/              ? Database (created automatically)
??? Images/            ? Put vehicle images here
    ??? Vehicles/
```

---

## ?? First Time Setup

### 1. Login as Administrator

- Click **"Admin Section"**
- Username: `admin`
- Password: `admin123`
- **IMPORTANT:** Change this password immediately!

### 2. Change Admin Password

- In Admin Menu, click **"Change Password"**
- Enter current password: `admin123`
- Enter new password (remember this!)
- Click **"Change Password"**

### 3. Add Vehicle Images

**Option A: Using the Application (Recommended)**

1. Stay in Admin Menu
2. Click **"Manage Vehicles & Images"**
3. Select a vehicle (e.g., M1 Abrams)
4. Click **"Upload Image"** for each sight type:
   - Daylight
   - Thermal
   - Night Vision
5. Browse to your image file
6. Repeat for all vehicles

**Option B: Manual Copy**

1. Copy image files to `Images/Vehicles/` folder
2. Organize in subfolders (recommended)
3. Use admin interface to assign images

### 4. Create Units (Optional)

1. In Admin Menu, click **"Manage Units"**
2. Click **"Add Unit"**
3. Enter unit name (e.g., "1st Battalion")
4. Select vehicles for this unit
5. Click **"Save"**

### 5. Add Students

1. In Admin Menu, click **"Manage Students"**
2. Click **"Add Student"**
3. Enter student name and rank
4. Assign to a unit (optional)
5. Click **"Save"**
6. Repeat for all students

---

## ?? For Students

### Taking Tests

1. **Click** "Student Section" from main menu
2. **Select** your name from dropdown
3. **Click** "Login"
4. **Complete** tests in order:
   - Pre-Test (always available)
   - Training (unlocks after Pre-Test)
   - Post-Test (unlocks after Training)

### Test Flow

```
Pre-Test (20 questions)
    ? Complete
Training Exercises (40 questions, repeatable)
    ? Complete
Post-Test (20 questions)
    ? Complete
View Progress
```

---

## ??? Adding Vehicle Images

### Minimum Requirements

You need **at least 20 vehicle images** before students can take tests.

**Example:** 
- 10 vehicles with 2 images each = 20 images ?
- 7 vehicles with 3 images each = 21 images ?

### Image Requirements

- **Format:** JPG, PNG, BMP, or GIF
- **Size:** Under 2 MB per image (recommended)
- **Resolution:** 800x600 or higher (recommended)
- **Types:** Daylight, Thermal, Night Vision

### Organized Structure (Recommended)

```
Images/
??? Vehicles/
    ??? Friendly/
    ?   ??? M1_Abrams/
    ?   ?   ??? Daylight.jpg
    ?   ?   ??? Thermal.jpg
    ?   ?   ??? NightVision.jpg
    ?   ??? M2_Bradley/
    ?       ??? ...
    ??? Enemy/
        ??? T72/
        ?   ??? ...
        ??? BMP2/
            ??? ...
```

---

## ?? Backup Your Data

### Quick Backup

**Copy the entire `ROC-V` folder** to another location:
- External drive
- Cloud storage
- Network share

Everything is included:
- Database
- Images
- Settings
- All student data

### Restore from Backup

Simply **copy the folder back** and run `ROC-V.exe`

---

## ?? Moving to Another Computer

### Method 1: Copy Entire Folder

1. Copy the entire `ROC-V` folder
2. Paste on new computer
3. Run `ROC-V.exe`
4. Done!

### Method 2: USB Drive

1. Copy `ROC-V` folder to USB drive
2. Plug USB into any computer
3. Run `ROC-V.exe` directly from USB
4. All data stays on USB

---

## ?? Important Notes

### Do NOT Delete These Folders

- **`Data/`** - Contains your database
- **`Images/`** - Contains vehicle images

Deleting these will **lose all your data**!

### .NET 8 Runtime Required

If the application doesn't start:

1. Download .NET 8 Runtime from Microsoft
2. Install it
3. Run `ROC-V.exe` again

**OR** use the self-contained version (larger but includes runtime)

---

## ?? Common Issues

### "Cannot find database file"

**Solution:** Make sure the `Data/` folder exists next to `ROC-V.exe`

### "Insufficient vehicle images"

**Solution:** Upload at least 20 vehicle images through the admin interface

### "Application won't start"

**Solution:**
1. Check if .NET 8 Runtime is installed
2. Run as Administrator
3. Check antivirus isn't blocking it

### "Images not showing"

**Solution:**
1. Verify images are in `Images/Vehicles/` folder
2. Check image file formats (JPG, PNG, BMP, GIF)
3. Re-assign images in Vehicle Management

---

## ?? Support

For detailed information, see:
- **`README.md`** - Complete user guide
- **`PORTABLE_DEPLOYMENT_GUIDE.md`** - Technical deployment guide
- **`Images/README.md`** - Image organization guide

---

## ? Quick Checklist

### Administrator Setup
- [ ] Run application
- [ ] Login as admin (admin/admin123)
- [ ] Change admin password
- [ ] Upload vehicle images (minimum 20)
- [ ] Create units (optional)
- [ ] Add students
- [ ] Assign students to units (optional)
- [ ] Test with sample student

### Student Usage
- [ ] Login with your name
- [ ] Complete Pre-Test
- [ ] Complete Training Exercise
- [ ] Complete Post-Test
- [ ] View your progress

### Backup
- [ ] Copy entire ROC-V folder to safe location
- [ ] Test restore from backup
- [ ] Schedule regular backups

---

## ?? You're Ready!

Your ROC-V Trainer is fully portable and ready to use anywhere!

**Need Help?** See the full documentation in `README.md` or `PORTABLE_DEPLOYMENT_GUIDE.md`

---

**ROC-V Trainer - Version 2.1.0 Portable Edition**  
**Recognition of Combatants - Vehicles Training System**
