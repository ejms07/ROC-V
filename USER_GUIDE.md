# ROC-V Trainer User Guide

**Recognition of Combatants - Vehicles Training System**  
**Version 2.1.0**  
**For .NET 8**

---

## Table of Contents

1. [Introduction](#introduction)
2. [Getting Started](#getting-started)
3. [Student Section](#student-section)
4. [Admin Section](#admin-section)
5. [Training Best Practices](#training-best-practices)
6. [Troubleshooting](#troubleshooting)
7. [FAQ](#faq)
8. [Technical Information](#technical-information)

---

## Introduction

### What is ROC-V Trainer?

ROC-V Trainer is a comprehensive vehicle identification training application designed for military personnel. It helps soldiers learn to identify friendly and enemy vehicles through various sight systems, improving battlefield awareness and reducing fratricide incidents.

### Key Features

- **Pre-Test, Training, and Post-Test modes** to measure learning progress
- **Multiple sight types**: Daylight, Thermal, and Night Vision views
- **Progress tracking** to monitor improvement over time
- **Admin tools** for managing vehicles, students, and reports
- **Secure password protection** for administrative functions
- **Export capabilities** for reports and statistics
- **Image-based testing**: Only vehicles with uploaded images are used in tests and practices

### Important: Vehicle Images Required

?? **CRITICAL REQUIREMENT**: Tests and training exercises require vehicles with valid images to function.

**Minimum Requirements (based on available images, not vehicles)**:
- **Pre-Test**: At least **20 images** (vehicle + sight type combinations)
- **Post-Test**: At least **20 images** (vehicle + sight type combinations)
- **Training Exercise**: At least **40 images** (vehicle + sight type combinations)

**Understanding Image Count**:
- Each vehicle can have up to 3 images (Daylight, Thermal, Night Vision)
- A vehicle with all 3 sight types = 3 images
- A vehicle with only 1 sight type = 1 image
- Example: 15 vehicles with 3 images each = 45 total images ? (enough for all tests)
- Example: 10 vehicles with 2 images each = 20 images ?? (enough for Pre/Post only, not Training)

Vehicles without images will NOT appear in any test or practice session.

**For Administrators**:
- Upload vehicle images BEFORE students begin training
- Each vehicle should have images for all three sight types when possible
- Training Exercise requires 40 images total (not 40 vehicles)
- Students will receive an error message if insufficient images available
- **Tip**: Upload 15+ vehicles with all 3 sight types to ensure 45+ images

**For Students**:
- If you see a warning about insufficient images, contact your administrator
- Cannot start tests until minimum image requirements are met
- Training Exercise shows vehicle names and descriptions to help you learn
- Same vehicle may appear with different sight types during training

### System Requirements

- **Operating System**: Windows 10 or later
- **Framework**: .NET 8 Runtime
- **Display**: 1024x768 minimum resolution
- **Storage**: 50 MB free space (more for vehicle images)
- **Permissions**: Write access to user application data folder

---

## Getting Started

### First Launch

1. **Double-click** the ROC-V.exe file to launch the application
2. You will see the **Main Menu** with three options:
   - STUDENT SECTION
   - ADMIN SECTION
   - ABOUT

### Main Menu Overview

![Main Menu](docs/main-menu.png)

- **STUDENT SECTION**: For trainees to register, take tests, and track progress
- **ADMIN SECTION**: Password-protected area for administrators (instructors, training NCOs)
- **ABOUT**: View application information, version, and credits
- **EXIT**: Close the application

---

## Student Section

### Registering as a New Student

#### First Time Users

1. Click **STUDENT SECTION** from the main menu
2. Click **Student Login / Register**
3. In the login dialog, you'll see two options:
   - **Register New Student** (top section)
   - **Select Existing Student** (bottom section)

4. To register:
   - Enter your **Name** (e.g., "John Smith")
   - Enter your **Rank/Unit** (e.g., "PFC, A Co 1-10 IN")
   - Click **Register New Student**

5. You are now logged in and can access all training features

#### Returning Students

1. Click **STUDENT SECTION** from the main menu
2. Click **Student Login / Register**
3. In the **Select Existing Student** section:
   - Choose your name from the dropdown list
   - Click **Select Student**

4. You are now logged in with your previous progress saved

### Understanding the Student Menu

Once logged in, you'll see:

- **Current Student**: Your name and rank/unit displayed at the top
- **Pre-Test**: Take your initial assessment
- **Training Exercise**: Practice vehicle identification
- **Post-Test**: Take your final assessment
- **View Progress**: See your scores and improvement
- **About**: View application information
- **Back**: Return to main menu

### Taking the Pre-Test

**Purpose**: Establishes your baseline knowledge before training begins.

#### Steps:

1. Click **Pre-Test** button
2. Read the on-screen instructions
3. For each vehicle image shown:
   - View the vehicle through the displayed sight type (Daylight, Thermal, or Night Vision)
   - Click **FRIENDLY** if you think it's a friendly (US) vehicle
   - Click **ENEMY** if you think it's an enemy vehicle
4. The test contains **20 questions**
5. Your time is tracked automatically
6. After completing all questions, you'll see your results:
   - Total questions
   - Correct answers
   - Score percentage
   - Time taken

#### Important Notes:

- You can only see your score **after** completing all questions
- If you close the test early, your progress will **NOT** be saved
- You can retake the pre-test if needed
- Try to complete it without help for accurate baseline measurement
- **Only vehicles with uploaded images** will appear in tests
- If you see a warning about insufficient vehicles, contact your administrator

?? **Cannot Start Test?**: 
- **Pre/Post Tests**: Need at least 20 images (vehicle + sight type combinations)
- **Training Exercise**: Needs at least 40 images (vehicle + sight type combinations)
- Remember: One vehicle can provide multiple images if it has multiple sight types
- Contact administrator to upload more vehicle images if needed

### Using Training Exercise

**Purpose**: Practice vehicle identification as many times as needed to improve your skills.

#### Steps:

1. Click **Training Exercise** button
2. Same format as Pre-Test but with **40 questions** (twice as many!)
3. **Vehicle names and descriptions are shown** to help you learn
4. View vehicles through different sight types
5. Click **FRIENDLY** or **ENEMY** for each vehicle
6. Review your score at the end
7. Repeat as many times as you want

#### Training Tips:

- Take multiple training sessions to improve
- **Study the vehicle names and descriptions** displayed during training
- Pay attention to distinctive features:
  - **Shape** of hull and turret
  - **Track/wheel configuration**
  - **Turret position** and size
  - **Gun length** and position
  - **Overall silhouette**
- Try to recognize vehicles in all three sight types
- The 40-question format gives you more exposure to different vehicles
- Use the names and descriptions to learn vehicle characteristics

#### Training Exercise Features:

- ? **40 Questions**: More practice than Pre/Post tests (which have 20)
- ? **Picture-Based**: Questions selected from all available images (vehicle + sight type combinations)
- ? **Multiple Appearances**: Same vehicle may appear with different sight types
- ? **Vehicle Names Displayed**: Learn what each vehicle is called
- ? **Descriptions Shown**: Understand vehicle types and purposes
- ? **Educational Focus**: Designed to help you learn, not just test
- ? **Unlimited Attempts**: Take as many times as needed

#### How Questions Are Selected:

**Training Exercise (40 questions)**:
- Selects from ALL available images
- If M1 Abrams has 3 images (Daylight, Thermal, Night Vision), it could appear 3 times
- If T-72 has 2 images (Daylight, Thermal), it could appear 2 times
- Provides variety in sight types for the same vehicle
- Helps you learn to identify vehicles in different viewing conditions

**Pre-Test & Post-Test (20 questions each)**:
- Same picture-based selection as Training Exercise
- But only 20 questions instead of 40
- Vehicles may repeat with different sight types

### Taking the Post-Test

**Purpose**: Measures your improvement after training.

#### Steps:

1. Complete Pre-Test first (required for comparison)
2. Complete several Training Exercises to prepare
3. Click **Post-Test** button
4. Answer 20 questions (same format as Pre-Test)
5. Review your results and compare to Pre-Test score

#### Post-Test Strategy:

- Take your time and think carefully
- Apply what you learned in training
- Don't rush—accuracy is more important than speed
- If you're not satisfied with your score, you can retake it

### Viewing Your Progress

**Purpose**: Track all your test results and measure improvement.

#### Steps:

1. Click **View Progress** button
2. You'll see a table showing:
   - **Date**: When you took the test
   - **Type**: Pre-Test, Training, or Post-Test
   - **Questions**: Total number of questions (usually 20)
   - **Correct**: Number of correct answers
   - **Score**: Percentage score
   - **Duration**: Time taken to complete

3. At the top, you'll see a summary:
   - Total tests taken
   - Pre-Test score
   - Post-Test score
   - **Improvement**: Change from Pre-Test to Post-Test

#### Understanding Your Results:

- **70% or higher**: Good proficiency
- **80% or higher**: Very good proficiency
- **90% or higher**: Excellent proficiency
- **Positive Improvement**: Shows learning progress
- **Multiple Training sessions**: Usually improve Post-Test scores

### Viewing Application Information

1. Click **About** button
2. View:
   - Application name and version
   - Description of the system
   - Author and copyright information
   - Technology stack (.NET version)
   - License information

---

## Admin Section

### Logging In as Administrator

#### Default Credentials:

- **Username**: `admin`
- **Password**: `admin123`

#### First Login Steps:

1. Click **ADMIN SECTION** from main menu
2. Enter username: `admin`
3. Enter password: `admin123`
4. Click **Login**
5. **IMMEDIATELY** click **Change Admin Password** and set a secure password

?? **SECURITY WARNING**: Always change the default password on first use!

### Admin Menu Overview

After logging in, you'll see:

- **Manage Vehicles & Images**: Add/edit/delete vehicles
- **View Reports & Statistics**: See training statistics
- **Manage Students**: View student list and progress
- **Change Admin Password**: Update your password
- **About**: View application information
- **Back**: Return to main menu (logs out)

### Managing Vehicles & Images

**Purpose**: Maintain the vehicle database and configure vehicle images.

#### Viewing Vehicles:

1. Click **Manage Vehicles & Images**
2. You'll see a table with all vehicles:
   - **ID**: Unique identifier
   - **Name**: Vehicle name (e.g., "M1 Abrams")
   - **Type**: Friendly or Enemy
   - **Description**: Additional details
   - **Has Daylight**: Whether daylight image is configured
   - **Has Thermal**: Whether thermal image is configured
   - **Has Night Vision**: Whether night vision image is configured

#### Adding a New Vehicle:

1. Click **Add Vehicle** button
2. Fill in the form:
   - **Name**: Official vehicle designation
   - **Type**: Select "Friendly" or "Enemy"
   - **Description**: Brief description (e.g., "Main Battle Tank - US")
3. Add images for each sight type:
   - Click **Browse...** next to each sight type
   - Select the image file (JPG, PNG, BMP, or GIF)
   - Supported paths: local files, network shares
4. Click **Save**

#### Editing an Existing Vehicle:

1. Select a vehicle from the list
2. Click **Edit Vehicle** button
3. Modify any information
4. Update or add new images
5. Click **Save**

#### Deleting a Vehicle:

1. Select a vehicle from the list
2. Click **Delete Vehicle** button
3. Confirm deletion
4. Vehicle is permanently removed

?? **Warning**: Deleting a vehicle cannot be undone!

#### Best Practices for Vehicle Images:

- **Resolution**: Use high-quality images (800x600 or higher)
- **Format**: JPG or PNG recommended
- **Clarity**: Ensure vehicles are clearly visible
- **Consistency**: Use similar angles and distances
- **Sight Types**: Try to configure all three views for each vehicle
- **Classification**: Verify images comply with security requirements
- **Organization**: Store images in a dedicated folder structure
- **Minimum Required**: At least 20 vehicles must have images before students can train

?? **IMPORTANT**: Vehicles without images will NOT appear in any tests or training exercises. Always verify that uploaded image paths are correct and files exist.

### Viewing Reports & Statistics

**Purpose**: Monitor training effectiveness and student performance.

#### Accessing Reports:

1. Click **View Reports & Statistics**
2. You'll see two sections:
   - **Statistics** (left side)
   - **Detailed Results** (right side)

#### Statistics Section Shows:

- **Total Students Enrolled**: Number of registered students
- **Total Tests Completed**: All tests taken across all students
- **Pre-Tests Statistics**:
  - Number completed
  - Average score
  - Highest score
  - Lowest score
- **Post-Tests Statistics**: Same metrics as Pre-Tests
- **Training Sessions**: Number and average score
- **Average Improvement**: Overall improvement from Pre to Post-Test

#### Detailed Results Table Shows:

- Student name and rank/unit
- Test type (Pre-Test, Training, Post-Test)
- Date and time
- Score percentage
- Questions answered
- Correct answers
- Duration

#### Exporting Reports:

1. Click **Export Report** button
2. Choose file format:
   - **Text File (.txt)**: Human-readable format
   - **CSV File (.csv)**: For Excel/spreadsheet analysis
3. Choose save location and filename
4. Click **Save**

#### Using Exported Data:

- **Text files**: Good for printing or reading
- **CSV files**: Import into Excel for:
  - Creating charts and graphs
  - Calculating additional statistics
  - Comparing student performance
  - Tracking trends over time

### Managing Students

**Purpose**: View student roster and access individual progress.

#### Viewing Student List:

1. Click **Manage Students**
2. See all registered students with:
   - **ID**: Unique student identifier
   - **Name**: Student's full name
   - **Rank/Unit**: Military rank and unit
   - **Enrollment Date**: When they registered
   - **Tests Taken**: Total number of tests completed

#### Viewing Individual Progress:

1. Select a student from the list
2. Click **View Progress**
3. See that student's complete test history
4. Review their scores and improvement

### Changing Admin Password

**Purpose**: Maintain security by using a strong, unique password.

#### Steps:

1. Click **Change Admin Password**
2. Enter **Current Password**
3. Enter **New Password** (minimum 6 characters)
4. Enter **Confirm New Password** (must match)
5. Click **Change Password**

#### Password Requirements:

- Minimum 6 characters
- No maximum length
- Can include letters, numbers, and special characters
- Case-sensitive

#### Password Best Practices:

- Use at least 12 characters
- Mix uppercase and lowercase letters
- Include numbers and special characters
- Don't use common words or personal information
- Don't share your password
- Change periodically (every 90 days recommended)

---

## Training Best Practices

### For Students

#### Before Training:

1. **Take the Pre-Test** without preparation to get an honest baseline
2. **Don't guess randomly**—try to make educated guesses
3. **Note your weak areas** from the Pre-Test

#### During Training:

1. **Take multiple Training Exercises** (at least 3-5 sessions)
2. **Study vehicle characteristics**:
   - Hull shape and size
   - Turret configuration
   - Track/wheel arrangement
   - Gun barrel characteristics
   - Overall silhouette
3. **Practice with all sight types**
4. **Take breaks** between training sessions
5. **Review progress** regularly

#### After Training:

1. **Wait until confident** before taking Post-Test
2. **Take your time** on the Post-Test
3. **Compare results** to measure improvement
4. **Continue training** if needed

### For Administrators/Instructors

#### Initial Setup:

1. **Change default password** immediately
2. **Add real vehicle images** for at least 20 vehicles (CRITICAL)
3. **Verify images are accessible** and paths are correct
4. **Test the system** with a dummy student account
5. **Brief students** on how to use the application

?? **CRITICAL FIRST STEP**: Upload images for at least 20 vehicles BEFORE students begin. Tests cannot run without sufficient vehicles with images.

#### During Training Period:

1. **Monitor student progress** regularly
2. **Identify struggling students** and provide additional help
3. **Review statistics** to assess training effectiveness
4. **Export reports** for record-keeping

#### Training Session Recommendations:

1. **Day 1**: Introduction and Pre-Test
2. **Days 2-4**: Training Exercises (minimum 5 sessions)
3. **Day 5**: Post-Test and review
4. **Minimum passing score**: 70% or higher
5. **Excellent performance**: 90% or higher

#### Group Training Tips:

- **Class size**: 10-15 students per instructor
- **Computer ratio**: 1 computer per student
- **Session length**: 2-3 hours total
- **Training time**: Allow 30-45 minutes for multiple training exercises
- **Testing time**: Allow 10-15 minutes per test

---

## Troubleshooting

### Common Issues and Solutions

#### Cannot Start Application

**Problem**: Application won't launch or crashes immediately.

**Solutions**:
- Verify .NET 8 Runtime is installed
- Run as Administrator
- Check Windows Event Viewer for error details
- Reinstall the application

#### Cannot Log In to Admin Section

**Problem**: Password not accepted.

**Solutions**:
- Verify username is `admin` (lowercase)
- Check Caps Lock is off
- If password was changed and forgotten, check with IT for reset procedure
- As last resort, delete `admin.txt` file to reset to default (admin123)

#### Images Not Displaying

**Problem**: Vehicle images show as gray placeholders.

**Solutions**:
- Verify image file paths are correct
- Ensure image files exist at specified locations
- Check file permissions (application must be able to read images)
- Use absolute paths or network UNC paths
- Verify image format is supported (JPG, PNG, BMP, GIF)

#### Data Not Saving

**Problem**: Test results or progress not saved.

**Solutions**:
- Ensure application has write permissions to `%APPDATA%\ROC_Trainer\`
- Close test properly (don't force close)
- Check available disk space
- Run application as Administrator

#### Slow Performance

**Problem**: Application runs slowly or freezes.

**Solutions**:
- Use smaller image files (under 2 MB each)
- Close other applications
- Check system resources (CPU, RAM)
- Store images on local drive rather than network share

#### Export Reports Fails

**Problem**: Cannot export reports to file.

**Solutions**:
- Choose a location with write permissions
- Ensure filename doesn't contain invalid characters
- Close the file if it's already open in another program
- Try a different file format (CSV vs TXT)

#### Cannot Start Test - Insufficient Vehicles

**Problem**: "Insufficient vehicles with images available for testing" message appears.

**Solutions**:
- **For Students**: Contact your administrator immediately
- **For Administrators**:
  - Upload images for at least 20 vehicles
  - Verify all image file paths are correct
  - Ensure image files exist at specified locations
  - Check that files are accessible (not on disconnected network drives)
  - Use "Manage Vehicles & Images" to verify which vehicles have images

### Data Recovery

#### Backup Location

All application data is stored in:
```
%APPDATA%\ROC_Trainer\
```

On Windows, this typically resolves to:
```
C:\Users\[Username]\AppData\Roaming\ROC_Trainer\
```

#### Files Stored:

- `admin.txt` - Admin credentials (hashed)
- `students.txt` - Student information
- `results.txt` - Test results
- `vehicles.txt` - Vehicle database

#### To Backup Data:

1. Close the ROC-V Trainer application
2. Navigate to `%APPDATA%\ROC_Trainer\`
3. Copy all `.txt` files to a backup location
4. Store backup in a secure location

#### To Restore Data:

1. Close the ROC-V Trainer application
2. Copy backup files to `%APPDATA%\ROC_Trainer\`
3. Overwrite existing files
4. Restart application

---

## FAQ

### General Questions

**Q: Do I need internet access to use ROC-V Trainer?**  
A: No, the application runs entirely offline. However, vehicle images must be accessible (local storage or network share).

**Q: Can multiple students use the same computer?**  
A: Yes! Each student logs in with their own profile. Their progress is tracked separately.

**Q: How many vehicles can I add to the database?**  
A: There's no hard limit, but for practical training purposes, 20-30 vehicles is recommended.

**Q: Can I use this on multiple computers?**  
A: Yes, but each computer maintains its own data. To share data, you'll need to manually copy data files or use network-shared vehicle images.

### Student Questions

**Q: What happens if I close the test before finishing?**  
A: Your progress will NOT be saved. You'll need to retake the test from the beginning.

**Q: Can I review the correct answers after a test?**  
A: Currently, the application shows only your overall score, not individual question results.

**Q: How many times can I take the Training Exercise?**  
A: Unlimited! Take it as many times as needed to improve.

**Q: Is there a time limit for tests?**  
A: No time limit, but your completion time is tracked. Take your time and focus on accuracy.

**Q: What's a good score?**  
A: 70% or higher shows proficiency. 80%+ is very good. 90%+ is excellent.

### Admin Questions

**Q: How many vehicle images are needed before students can train?**  
A: At least 40 images (vehicle + sight type combinations) for Training Exercise, 20 for Pre/Post tests. Example: 15 vehicles with all 3 sight types = 45 images total.

**Q: Does each vehicle need all three sight type images?**  
A: No. A vehicle needs at least ONE valid image to be included. However, having all three sight types:
- Provides better training variety
- Increases total available images
- Allows same vehicle to appear with different sight types

**Q: What happens if I have 10 vehicles with 2 images each?**  
A: You have 20 total images - enough for Pre/Post tests but NOT enough for Training Exercise (which needs 40).

**Q: Can the same vehicle appear multiple times in a test?**  
A: Yes! If a vehicle has multiple sight types, each sight type counts as a separate question. This helps students learn to identify vehicles in different viewing conditions.

**Q: What happens to vehicles without images?**
They are excluded from all tests and training exercises but remain in the database for future use.

---

## Technical Information

### Application Architecture

- **Platform**: .NET 8 (Windows)
- **UI Framework**: Windows Forms
- **Data Storage**: Text-based files
- **Password Security**: SHA-256 hashing
- **Architecture Pattern**: Model-View-Controller with Data Manager

### Data Storage Format

#### Students File Format
```
ID|Name|RankUnit|EnrollmentDate
1|John Smith|PFC, A Co 1-10 IN|2025-01-15 10:30:00
```

#### Results File Format
```
ID|StudentID|TestType|Date|TotalQuestions|CorrectAnswers|Score|DurationSeconds
1|1|PreTest|2025-01-15 11:00:00|20|15|75.00|450
```

#### Vehicles File Format
```
ID|Name|Type|Description|SightType:ImagePath|SightType:ImagePath|...
1|M1 Abrams|Friendly|Main Battle Tank|Daylight:C:\Images\M1_day.jpg|Thermal:C:\Images\M1_thermal.jpg
```

### Security Features

- **Password Hashing**: SHA-256 with salt
- **No Plain Text Passwords**: Credentials never stored in readable form
- **Session-based Access**: Admin access requires login per session
- **File Permissions**: Uses Windows user permissions for data access

### System Files

- **Application**: `ROC-V.exe`
- **Icon**: `ROC-V.ico`
- **Data Folder**: `%APPDATA%\ROC_Trainer\`
- **Configuration**: Stored in data files

### Supported Image Formats

- JPEG (.jpg, .jpeg)
- PNG (.png)
- BMP (.bmp)
- GIF (.gif)

### Network Deployment

For network installations:
1. Install application on each workstation
2. Store vehicle images on network share
3. Use UNC paths for images (e.g., `\\Server\Share\Images\vehicle.jpg`)
4. Ensure all users have read access to image share
5. Each workstation maintains its own student/results data

---

## Support and Contact

### Getting Help

1. **Check this User Guide** for answers to common questions
2. **Review the FAQ section** for quick solutions
3. **Contact your training administrator** for system-specific issues
4. **Check the About dialog** for version information

### Reporting Issues

When reporting problems, include:
- Application version (from About dialog)
- Operating System version
- Detailed description of the problem
- Steps to reproduce the issue
- Any error messages
- Screenshots if applicable

### Additional Documentation

- **README.md**: Quick reference and overview
- **LICENSE.txt**: Licensing information
- **About Dialog**: Version and author information

---

## Appendix: Default Vehicles

### Friendly Vehicles (US Military)

1. **M1 Abrams**
   - Type: Main Battle Tank
   - Key Features: Large turret, long gun barrel, distinctive angular hull

2. **M2 Bradley**
   - Type: Infantry Fighting Vehicle
   - Key Features: Box-like turret, medium gun, troop compartment

3. **M113**
   - Type: Armored Personnel Carrier
   - Key Features: Box-shaped, small profile, no turret

4. **HMMWV**
   - Type: High Mobility Multipurpose Wheeled Vehicle
   - Key Features: Wheeled (not tracked), open or closed top variants

5. **Stryker**
   - Type: Armored Fighting Vehicle
   - Key Features: Eight wheels, angular sloped armor, multiple variants

### Enemy Vehicles (Threat Forces)

1. **T-72**
   - Type: Main Battle Tank
   - Key Features: Low profile, rounded turret, external fuel drums

2. **T-90**
   - Type: Main Battle Tank
   - Key Features: Similar to T-72 but more modern, distinctive ERA blocks

3. **BMP-2**
   - Type: Infantry Fighting Vehicle
   - Key Features: Low profile, small turret, rear troop compartment

4. **BTR-80**
   - Type: Armored Personnel Carrier
   - Key Features: Eight wheels, boat-like hull, amphibious

5. **BRDM-2**
   - Type: Reconnaissance Vehicle
   - Key Features: Four wheels, small profile, often has turret

---

## Quick Reference Card

### Student Quick Start
1. Launch ROC-V Trainer
2. Click STUDENT SECTION
3. Click Student Login / Register
4. Register or select your profile
5. Take Pre-Test
6. Complete Training Exercises (3-5 sessions)
7. Take Post-Test
8. View Progress

### Admin Quick Start
1. Launch ROC-V Trainer
2. Click ADMIN SECTION
3. Login: admin / admin123
4. CHANGE PASSWORD (first time)
5. Add vehicle images
6. Monitor student progress
7. Export reports as needed

### Keyboard Shortcuts
- **F** - Friendly (in test mode)
- **E** - Enemy (in test mode)
- **Alt+F4** - Close window
- **Esc** - Cancel/Back (in dialogs)

### Minimum Training Standards
- Pre-Test: Baseline (no minimum)
- Training: At least 3-5 sessions
- Post-Test: 70% or higher for proficiency
- Improvement: Positive change from Pre to Post

---

**End of User Guide**

*For additional support or questions, contact your training administrator or refer to the About dialog for version and contact information.*
