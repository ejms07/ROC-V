# Vehicle Images Folder

This folder is for storing vehicle images used in the ROC-V Trainer application.

## ?? Recommended Folder Structure

```
Images/
??? Vehicles/
    ??? Friendly/
    ?   ??? M1_Abrams/
    ?   ?   ??? Daylight.jpg
    ?   ?   ??? Thermal.jpg
    ?   ?   ??? NightVision.jpg
    ?   ??? M2_Bradley/
    ?   ?   ??? ...
    ?   ??? ...
    ??? Enemy/
        ??? T72/
        ?   ??? ...
        ??? ...
```

## ??? Image Requirements

- **Formats:** JPG, PNG, BMP, GIF
- **Size:** Under 2 MB per image recommended
- **Resolution:** 800x600 or higher recommended
- **Sight Types:** Daylight, Thermal, NightVision

## ?? Adding Images

### Via Application (Recommended)

1. Login as admin (default: admin/admin123)
2. Click "Manage Vehicles & Images"
3. Select a vehicle from the list
4. Click "Upload Image" for each sight type
5. Browse to your image file and select it

### Manual Method

1. Copy your image files to this folder
2. Organize in subfolders (optional but recommended)
3. Use the application to assign images to vehicles

## ?? Tips

- **Organize by vehicle type** (Friendly/Enemy)
- **Use subfolders per vehicle** for better organization
- **Use descriptive filenames** (e.g., M1_Abrams_Daylight.jpg)
- **Keep backups** of all images
- **Compress large images** before uploading

## ?? Important

- The application stores **relative paths** to images
- Keep the same folder structure when moving the application
- If you move images, you'll need to re-assign them in Vehicle Management

## ?? Image Path Storage

When you upload an image through the application, it stores the path relative to this folder:

**Example:**
```
Image File: Images/Vehicles/M1_Abrams/Daylight.jpg
Stored As: Vehicles/M1_Abrams/Daylight.jpg
```

This ensures the application remains portable!

---

**For detailed instructions, see the main README.md or PORTABLE_DEPLOYMENT_GUIDE.md**
