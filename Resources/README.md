# Resources Folder

This folder contains resource files used by the ROC-V Trainer application.

## Contents

### paypal-qr.png
PayPal QR code for donations to support the development of ROC-V Trainer.

**How it's used:**
- Displayed in the donation dialog when users click "?? Support this project" in the About window
- Users can scan this QR code with their PayPal app to make a donation
- Alternative button opens PayPal.me link in browser

**To update:**
1. Generate a new PayPal QR code from PayPal's website
2. Save it as `paypal-qr.png` in this folder
3. Recommended size: 220x220 pixels or larger (will be scaled to fit)
4. Format: PNG (supports transparency)

**PayPal QR Code Generation:**
1. Log into PayPal
2. Go to Settings ? Payment buttons
3. Create QR code for your PayPal.me link
4. Download and save as `paypal-qr.png`

---

## Adding More Resources

To add additional resource files:

1. Place files in this `Resources\` folder
2. Update `ROC.csproj` to include the file:
   ```xml
   <Content Include="Resources\your-file.ext">
     <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
   </Content>
   ```
3. Rebuild the project

---

**Note:** This folder and its contents are automatically copied to the build output directory.
