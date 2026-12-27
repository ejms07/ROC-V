# ROC-V Trainer - Recognition of Combatants - Vehicles

A comprehensive vehicle identification training application for military personnel with separate Student and Admin sections. **ROC-V v2.1.0 includes SQLite database, portable deployment, and professional Help system.**

## 🎯 Quick Start

### For Students
1. Launch `ROC-V.exe`
2. Click "STUDENT SECTION"
3. Select your name and click "Login"
4. Complete **Pre-Test** → **Training** → **Post-Test**
5. Click "Help" button for guidance at any time

### For Administrators
1. Launch `ROC-V.exe`
2. Click "ADMIN SECTION"
3. Login with credentials: `admin` / `admin123` ⚠️ **Change immediately!**
4. Follow the 7-step setup checklist
5. Upload at least 20 vehicle images before students can test

## 📋 Table of Contents

- [Features](#features)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Student Guide](#student-guide)
- [Administrator Guide](#administrator-guide)
- [Technology Stack](#technology-stack)
- [Support](#support)

---

## ✨ Features

### Version 2.1.0 Highlights

| Feature | Description |
|---------|-------------|
| 🗄️ **SQLite Database** | Replaced text files with robust SQLite database |
| 🚀 **Portable Deployment** | No installation required - run from USB, network, or local folder |
| 📱 **Help System** | Professional HTML user guide accessible from all windows |
| 💝 **Donation Support** | PayPal QR code integration to support project development |
| 🌐 **GitHub Integration** | Website link to developer's GitHub profile |
| 🔒 **Enhanced Security** | SHA-256 password hashing, SQL injection prevention |
| 📊 **Advanced Reporting** | Detailed progress tracking and export capabilities |

### Student Features

#### Test Flow (Structured Learning)
```
┌─────────────┐
│  PRE-TEST   │ ← Assess baseline (20 questions)
└──────┬──────┘
       │ Must complete to unlock Training
       ↓
┌──────────────┐
│   TRAINING   │ ← Practice & learn (repeatable, 40 questions)
└──────┬───────┘
       │ Must complete to unlock Post-Test
       ↓
┌──────────────┐
│  POST-TEST   │ ← Measure improvement (20 questions)
└──────────────┘
```

#### Test Features
- **Multiple Sight Types**: Daylight, Thermal, Night Vision
- **Random Questions**: Different vehicles on each attempt
- **Immediate Feedback**: Training mode shows correct answers
- **Score Tracking**: Automatic progress recording
- **Unlimited Attempts**: Repeat tests anytime (except Post-Test initially)

#### Progress Tracking
- View all test results and scores
- Compare Pre-Test vs Post-Test performance
- Track improvement over time
- See completion dates and time taken

#### Help System
- **Help Button**: Available from Student Menu and other windows
- **Interactive Guide**: Professional HTML documentation
- **Comprehensive Topics**: Instructions for all features
- **Offline Access**: No internet required

### Administrator Features

#### System Setup (7-Step Checklist)
1. ✅ Change admin password
2. ✅ Upload vehicle images (minimum 20)
3. ✅ Create units (optional)
4. ✅ Assign vehicles to units
5. ✅ Add students
6. ✅ Assign students to units
7. ✅ Test with sample student

#### Vehicle Management
- Add/Edit/Delete vehicles
- Upload multiple image types per vehicle
- Manage by unit for organized training
- Image formats: JPG, PNG, BMP, GIF
- Minimum file size: None; Recommended: <2MB

#### Student Management
- Add/Edit/Delete student accounts
- Assign to units/training groups
- View enrollment dates
- Track test attempts

#### Reporting & Analytics
- View all student scores
- Individual student progress reports
- Overall training statistics
- Export to CSV or TXT format
- Track average improvements

#### Security
- Password-protected admin section
- Change password anytime
- Secure SHA-256 hashing
- Default password warning

#### Help System
- **Help Button**: Available from Admin Menu
- **Admin-Specific Section**: Detailed management guides
- **Setup Instructions**: Step-by-step procedures
- **Best Practices**: Recommended configurations

### General Features

- **About Window**: Application info, GitHub link, donation support, and a manual **Check for updates** button
- **Portable**: Copy folder to USB or network share
- **Offline**: Runs offline; checking for updates and opening online links require internet access
- **Cross-Platform**: Works on Windows 10/11 (ARM64 and x64)
- **Professional UI**: Clean, intuitive Windows Forms interface

To check for updates, select **About** on the main menu, then **Check for updates**.
The app compares its installed version with the latest published, non-prerelease
GitHub release. If a newer release is available, you can open its release page
and download the appropriate executable manually; no update is installed automatically.
An internet connection is required. Older installers built before release-tag
versioning was added may report the version embedded when they were built rather
than their installer version.
Release tags must use `v` followed by a semantic version (for example `v2.1.0`);
the release workflow embeds that version in the application.

Every push builds separate self-contained, single-file executables for Windows
x64 and Windows ARM64. Download `ROC-V-win-x64` or `ROC-V-win-arm64` from the
GitHub Actions run's artifacts, extract the `.exe`, and run it from a writable
folder. Tagged `v*` pushes also publish both executables as release assets.
Branch builds use the version in `ROC.csproj`; they are not new releases and
the update checker only compares against published GitHub releases.
No .NET installation is needed. The executable creates a `Data` folder alongside
it for the database; preserve that folder when replacing the executable. Vehicle
images remain separate user-provided files. The .NET runtime extracts bundled
native dependencies to its per-user cache at startup, and the bundled help guide
is written to `%LOCALAPPDATA%\ROC-V\Help` when opened.

---

## 🖥️ System Requirements

| Requirement | Specification |
|-------------|-----------------|
| **OS** | Windows 10 or 11 (64-bit) |
| **RAM** | 2 GB minimum, 4 GB recommended |
| **Disk Space** | 500 MB (minimum), 2 GB (with images) |
| **Display** | 1024×768 minimum, 1920×1080 recommended |
| **.NET Runtime** | Included in the self-contained executable |
| **Browser** | Windows default browser (for Help system) |

---

## 📦 Installation & Deployment

### Option 1: Local Installation
1. Download the executable for your Windows architecture to a writable folder
2. Double-click the downloaded executable
3. Application automatically creates required folders
4. Change default admin password

### Option 2: USB Deployment (Portable)
1. Copy the executable and any existing `Data` folder and vehicle images to the USB drive
2. On a compatible Windows computer, run the executable from USB
3. Application works exactly as if installed locally
4. No installation or administrator privileges required

### Option 3: Network Deployment
1. Place ROC folder on network share
2. Users access via UNC path or mapped drive
3. Database and images remain on network
4. All computers connect to same database

### First-Time Setup
```
Application Launch
    ↓
Creates Data folder (rocv.db SQLite database)
    ↓
Creates Images folder (for vehicle photos)
    ↓
Creates Resources folder (supporting files)
    ↓
Ready to Use!
```

---

## 👨‍🎓 Student Guide

### Logging In

1. Launch application → Click "STUDENT SECTION"
2. If registered: Select name from dropdown → Click "Login"
3. If new: Click "Student Login / Register" → Enter name/rank → Register

### Taking Tests

#### Pre-Test (Baseline Assessment)
- **Purpose**: Assess starting knowledge before training
- **Questions**: 20 random vehicles
- **Feedback**: Score shown after completion
- **Retakeable**: Yes, unlimited times
- **Time**: ~10-15 minutes
- **Unlock Requirements**: None (always available)

#### Training Exercises (Practice & Learning)
- **Purpose**: Learn vehicle identification
- **Questions**: 40 random vehicles
- **Feedback**: Shows correct answer after each question
- **Retakeable**: Yes, unlimited times (recommended 3-5 sessions)
- **Time**: ~20-30 minutes per session
- **Unlock Requirements**: Must complete Pre-Test first

#### Post-Test (Final Assessment)
- **Purpose**: Measure improvement after training
- **Questions**: 20 random vehicles
- **Feedback**: Score shown after completion
- **Retakeable**: Yes, can retake to improve score
- **Time**: ~10-15 minutes
- **Unlock Requirements**: Must complete Pre-Test AND Training first

### Viewing Progress

1. Click "View Progress" from Student Menu
2. See all completed tests in chronological order
3. Compare Pre-Test and Post-Test scores
4. Export results if needed

### Tips for Success

💡 **Study Strategy**
- Take multiple Training sessions before Post-Test
- Most students take 3-5 sessions for improvement
- Review vehicles you struggle with
- Check with administrator for target scores

💡 **Performance**
- No time pressure - take your time
- Attend to sight type (Daylight/Thermal/Night Vision)
- Think before selecting answers
- Learn vehicle profiles and distinguishing features

---

## 👨‍💼 Administrator Guide

### First-Time Setup Checklist

**Step 1: Change Admin Password** ⚠️ CRITICAL
- From Admin Menu → "Change Admin Password"
- Default: `admin123` (must change!)
- Minimum 6 characters
- Remember for future logins

**Step 2: Upload Vehicle Images** ⚠️ REQUIRED
- Minimum 20 images needed for Pre/Post Tests
- 40 images for Training exercises
- Steps:
  1. Click "Manage Vehicles & Images"
  2. Select a vehicle
  3. Upload images for: Daylight, Thermal, Night Vision
  4. Repeat for all vehicles

**Step 3: Create Units** (Optional)
- Click "Manage Units" from Admin Menu
- Create unit groups (e.g., "A Company", "B Company")
- Helps organize students and vehicles

**Step 4: Assign Vehicles to Units** (If using units)
- Select unit → Add vehicles
- Students only see vehicles in their unit
- Allows customized training per unit

**Step 5: Add Students**
- Click "Manage Students"
- Enter name, rank, unit assignment
- Students can now login

**Step 6: Verify Configuration**
- Check that vehicles have images
- Confirm students are assigned
- Review unit structure

**Step 7: Test with Sample Student**
- Create test student account
- Login as student
- Verify Pre-Test works
- Ensure images display properly

### Managing Vehicles

#### Adding Vehicles
1. "Manage Vehicles & Images" → "Add Vehicle"
2. Enter vehicle name (e.g., "M1 Abrams")
3. Upload Daylight, Thermal, Night Vision images
4. Click Save

#### Image Requirements
| Property | Specification |
|----------|------------------|
| **Format** | JPG, PNG, BMP, GIF |
| **Size** | <2 MB recommended |
| **Resolution** | 800×600 minimum |
| **Count** | Min 20 for testing |

#### Editing Vehicles
1. Click "Manage Vehicles & Images"
2. Select vehicle → Edit
3. Update images or information
4. Save changes

### Managing Students

#### Adding Students
1. Click "Manage Students" from Admin Menu
2. Enter student information:
   - Name (required)
   - Rank (optional)
   - Unit (if using units)
3. Click "Add Student"

#### Viewing Student Progress
1. Click "Manage Students"
2. Select student → "View Progress"
3. See all test results and scores
4. Export individual progress if needed

#### Deleting Students
⚠️ **Warning**: Also deletes all test results
1. Click "Manage Students"
2. Select student → "Delete"
3. Confirm deletion

### Viewing Reports

#### Reports Available
- **All Students Report**: Overview of all scores
- **Individual Reports**: Per-student detailed progress
- **Export**: Save to CSV or TXT format

#### Interpreting Scores
- **Pre-Test**: Baseline before training (0-100%)
- **Training**: Practice sessions (scores not averaged)
- **Post-Test**: Final assessment (0-100%)
- **Improvement**: (Post-Test - Pre-Test) percentage points

### Security Best Practices

1. ✅ **Change Default Password** - Immediately on first login
2. ✅ **Backup Regularly** - Copy ROC folder weekly
3. ✅ **Limit Access** - Restrict admin computer access
4. ✅ **Update Images** - Keep vehicle images current
5. ✅ **Review Logs** - Check reports for anomalies

---

## 💾 Data Management

### Database Structure

**SQLite Database: `rocv.db`**
Located in `Data` folder, contains:
- Admin credentials (encrypted)
- Student profiles
- Test results
- Vehicle information
- Unit assignments

### Backup Procedures

**Automatic**
- Application maintains database integrity
- No manual intervention needed

**Manual Backup**
1. Stop application
2. Copy entire ROC folder to backup location
3. Includes database, images, and config

**Restoration**
1. Restore folder from backup
2. Replace current ROC folder
3. Run application normally

### Portable Deployment

**Complete Package**
```
C:\Users\[Username]\source\repos\ROC\
├── ROC-V.exe                    ← Main application
├── rocv.db (in Data folder)     ← SQLite database
├── Images/                      ← Vehicle photos
├── Resources/                   ← PayPal QR code
├── UserGuide.html              ← Help documentation
└── [supporting files]
```

**No External Dependencies**
- Database: Self-contained SQLite file
- Images: Local or network storage
- Files: All contained in app folder
- Deployment: Copy and run anywhere

---

## 🛠️ Technology Stack

| Component | Technology |
|-----------|------------|
| **Framework** | .NET 8.0 Windows |
| **UI** | Windows Forms |
| **Database** | SQLite (Microsoft.Data.Sqlite 8.0.0) |
| **Security** | SHA-256 Password Hashing |
| **Architecture** | Portable Deployment Model |
| **Deployment** | Self-contained, no installation |

### Architecture Highlights

- **Portable**: All files in app directory
- **Lightweight**: Minimal dependencies
- **Fast**: Optimized for quick startup
- **Secure**: No registry dependencies
- **Cross-Platform**: Supports ARM64 and x64

---

## 📚 Help & Documentation

### In-Application Help

**Help Button Available From:**
- Main Menu
- Student Section
- Admin Section
- About Window

**Opens:**
- Professional HTML user guide
- Complete feature documentation
- Step-by-step instructions
- Frequently asked questions
- Troubleshooting guide

### Additional Documentation Files

- `USER_GUIDE.md` - Markdown version of help
- `QUICK_START.md` - Quick setup guide
- `PORTABLE_DEPLOYMENT_GUIDE.md` - Deployment instructions
- `PAYPAL_DONATION_FEATURE.md` - Donation system details
- `LICENSE.txt` - MIT License

---

## 💝 Support the Project

ROC-V Trainer is developed and maintained as a community project. If you find this application valuable, consider supporting its continued development:

### Donate via PayPal
1. Click "About" from any window
2. Click "💝 Support this project" link
3. Scan QR code or use PayPal.me link
4. Your donation supports:
   - Continued development
   - Bug fixes and improvements
   - New features
   - Documentation updates

### GitHub
- **Repository**: https://github.com/ejms07/ROC-V-Trainer
- **Author**: Ernesto J. Martinez-Santiago
- **Profile**: https://github.com/ejms07

---

## ❓ Frequently Asked Questions

### General

**Q: Do I need internet to use ROC-V Trainer?**
A: No, the application runs completely offline except for PayPal donations.

**Q: Can I run it from a USB drive?**
A: Yes! The entire application is portable and can run from USB, network share, or local folder.

**Q: How many students can use the application?**
A: Unlimited students can create accounts. Only one can be logged in at a time on a single computer.

### Students

**Q: Why can't I access the Post-Test?**
A: You must complete both Pre-Test and Training first. This ensures proper learning progression.

**Q: Can I retake tests?**
A: Yes! You can retake Pre-Test and Post-Test multiple times. Training can be repeated unlimited times.

**Q: How many training sessions should I do?**
A: Most students take 3-5 sessions before Post-Test. Check with your instructor for target scores.

### Administrators

**Q: How many vehicle images do I need?**
A: Minimum 20 images for Pre/Post Tests, 40 for Training exercises (each vehicle can have 3 sight types).

**Q: What if I forget the admin password?**
A: Contact your system administrator or use database recovery procedures.

**Q: How do I backup student data?**
A: Copy the entire ROC folder to a backup location. This includes database and images.

**Q: Can I use this on a network?**
A: Yes! Place the folder on a network share. All computers access the same database.

---

## 🔐 Security Information

### Password Security
- ⚠️ **Default Password**: `admin123` (MUST change immediately)
- **Hashing**: SHA-256 encryption
- **Minimum**: 6 characters
- **Best Practice**: Use strong, unique passwords

### Data Protection
- SQLite database file encrypted by Windows
- No sensitive data in plain text
- Secure access control
- Regular backups recommended

### Compliance
- **Military Use**: Subject to ITAR regulations
- **Classification**: Handle per regulations
- **Storage**: Secure, restricted access
- **Audit**: Log all training sessions

---

## 📞 Support

### Getting Help

1. **In-Application**
   - Click "Help" button (available in most windows)
   - View comprehensive user guide
   - Search FAQ for common questions

2. **Documentation**
   - Read included markdown files
   - Check QUICK_START.md for setup
   - Review PORTABLE_DEPLOYMENT_GUIDE.md

3. **GitHub**
   - Visit: https://github.com/ejms07
   - Check project repository
   - Report issues or request features

4. **Direct**
   - Contact: Ernesto J. Martinez-Santiago
   - GitHub: @ejms07
   - PayPal Donation: Support project development

---

## 📄 License

ROC-V Trainer is licensed under the **MIT License**.

**Key Points:**
- ✅ Free to use
- ✅ Modify and distribute
- ✅ Use commercially
- ❌ No warranty provided
- ❌ Not liable for damages

See `LICENSE.txt` for full license text.

---

## 🚀 Version History

### Version 2.1.0 (Current)
- ✅ Updated application and installer version metadata
- ✅ Updated portable and distribution build naming
- ✅ Manual GitHub release update checking

### Version 2.0
- ✅ SQLite database (replaced text files)
- ✅ Portable deployment architecture
- ✅ Professional HTML help system
- ✅ PayPal donation integration
- ✅ GitHub website link
- ✅ Enhanced security (SQL injection prevention)
- ✅ Advanced reporting capabilities
- ✅ Support for ARM64 architecture

### Version 1.0 (Legacy)
- Basic vehicle identification training
- Text file-based storage
- Windows Forms UI
- Pre/Training/Post-Test flow

---

## 🎓 Future Enhancements

Planned features for future releases:
- Role-based access (multiple admin accounts)
- Mobile app companion
- Multimedia support (video/audio)
- Difficulty levels and adaptive testing
- Certification printing
- Advanced analytics dashboard
- Multi-language support
- Automated backups

---

## ⚠️ Important Notes

### For Students
- Follow test progression: Pre-Test → Training → Post-Test
- Multiple training sessions recommended
- Take your time - no time pressure
- Focus on distinguishing vehicle features

### For Administrators
1. **Security**: Change default password immediately
2. **Setup**: Complete 7-step checklist before use
3. **Images**: Upload minimum 20 vehicle images
4. **Backup**: Regular backups of entire ROC folder
5. **Compliance**: Ensure proper classification handling

---

## 📊 Application Statistics

- **Build**: .NET 8 Windows Forms
- **Database**: SQLite
- **Deployment Size**: ~5 MB (+ images)
- **Memory Usage**: 50-100 MB (typical)
- **Performance**: Sub-second load times
- **Scalability**: Up to 1000+ students
- **Portability**: 100% self-contained

---

## 🎉 Conclusion

ROC-V Trainer v2.1.0 provides a professional, portable, and feature-rich vehicle identification training system. Whether deployed locally, on USB, or on a network, the application delivers consistent, high-quality training with comprehensive student progress tracking.

For questions or support, refer to the built-in Help system (click Help button) or visit the GitHub repository.

**Happy Training!** 🎯

---

**ROC-V Trainer v2.1.0**
Copyright © 2025 Ernesto J. Martinez-Santiago
Licensed under MIT License
Built with .NET 8 | SQLite | Windows Forms
