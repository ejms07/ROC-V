# Generate ROC-V Application Icon
# Creates a multi-size .ico file for the military vehicle recognition application

Add-Type -AssemblyName System.Drawing

function Create-IconBitmap {
    param([int]$size)
    
    $bmp = New-Object System.Drawing.Bitmap($size, $size)
    $graphics = [System.Drawing.Graphics]::FromImage($bmp)
    
    # Set high quality rendering
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    
    # Clear with transparent background
    $graphics.Clear([System.Drawing.Color]::Transparent)
    
    # Define military colors
    $darkBrown = [System.Drawing.Color]::FromArgb(121, 103, 71)
    $darkGreen = [System.Drawing.Color]::FromArgb(72, 102, 72)
    $lightGreen = [System.Drawing.Color]::FromArgb(130, 138, 98)
    $cream = [System.Drawing.Color]::FromArgb(232, 228, 192)
    $black = [System.Drawing.Color]::FromArgb(0, 0, 0)
    
    $centerX = $size / 2
    $centerY = $size / 2
    $radius = ($size - 4) / 2
    
    # Draw outer black circle
    $blackPen = New-Object System.Drawing.Pen($black, $size * 0.06)
    $graphics.DrawEllipse($blackPen, 2, 2, $size - 4, $size - 4)
    $blackPen.Dispose()
    
    # Create circular clip
    $circlePath = New-Object System.Drawing.Drawing2D.GraphicsPath
    $circlePath.AddEllipse(2, 2, $size - 4, $size - 4)
    $graphics.SetClip($circlePath)
    
    # Draw three sections
    # Top-left (truck) - brown
    $brush1 = New-Object System.Drawing.SolidBrush($darkBrown)
    $graphics.FillPie($brush1, 2, 2, $size - 4, $size - 4, 135, 120)
    $brush1.Dispose()
    
    # Top-right (helicopter) - dark green
    $brush2 = New-Object System.Drawing.SolidBrush($darkGreen)
    $graphics.FillPie($brush2, 2, 2, $size - 4, $size - 4, 15, 120)
    $brush2.Dispose()
    
    # Bottom (tank) - light green
    $brush3 = New-Object System.Drawing.SolidBrush($lightGreen)
    $graphics.FillPie($brush3, 2, 2, $size - 4, $size - 4, 255, 120)
    $brush3.Dispose()
    
    $graphics.ResetClip()
    
    # Draw dividing lines
    $dividerPen = New-Object System.Drawing.Pen($black, $size * 0.02)
    
    $angle1 = 135 * [Math]::PI / 180
    $graphics.DrawLine($dividerPen, $centerX, $centerY,
        $centerX + $radius * [Math]::Cos($angle1),
        $centerY + $radius * [Math]::Sin($angle1))
    
    $angle2 = 15 * [Math]::PI / 180
    $graphics.DrawLine($dividerPen, $centerX, $centerY,
        $centerX + $radius * [Math]::Cos($angle2),
        $centerY + $radius * [Math]::Sin($angle2))
    
    $angle3 = 255 * [Math]::PI / 180
    $graphics.DrawLine($dividerPen, $centerX, $centerY,
        $centerX + $radius * [Math]::Cos($angle3),
        $centerY + $radius * [Math]::Sin($angle3))
    
    $dividerPen.Dispose()
    
    # Draw vehicle silhouettes
    $creamBrush = New-Object System.Drawing.SolidBrush($cream)
    
    # Truck (top-left)
    $x = $size * 0.15
    $y = $size * 0.25
    $w = $size * 0.25
    $h = $size * 0.12
    $graphics.FillRectangle($creamBrush, $x + $w * 0.3, $y + $h * 0.2, $w * 0.5, $h * 0.4)
    $graphics.FillRectangle($creamBrush, $x + $w * 0.55, $y, $w * 0.35, $h * 0.5)
    $graphics.FillEllipse($creamBrush, $x + $w * 0.1, $y + $h * 0.6, $h * 0.7, $h * 0.7)
    $graphics.FillEllipse($creamBrush, $x + $w * 0.65, $y + $h * 0.6, $h * 0.7, $h * 0.7)
    
    # Helicopter (top-right)
    $x = $size * 0.58
    $y = $size * 0.23
    $w = $size * 0.28
    $h = $size * 0.12
    $graphics.FillRectangle($creamBrush, $x, $y, $w * 0.9, $h * 0.1)
    $graphics.FillEllipse($creamBrush, $x + $w * 0.42, $y - $h * 0.05, $h * 0.25, $h * 0.25)
    $points = @(
        [System.Drawing.PointF]::new($x + $w * 0.15, $y + $h * 0.35),
        [System.Drawing.PointF]::new($x + $w * 0.75, $y + $h * 0.35),
        [System.Drawing.PointF]::new($x + $w * 0.85, $y + $h * 0.6),
        [System.Drawing.PointF]::new($x + $w * 0.1, $y + $h * 0.6)
    )
    $graphics.FillPolygon($creamBrush, $points)
    $graphics.FillRectangle($creamBrush, $x + $w * 0.75, $y + $h * 0.42, $w * 0.2, $h * 0.12)
    $graphics.FillEllipse($creamBrush, $x + $w * 0.3, $y + $h * 0.75, $h * 0.2, $h * 0.2)
    $graphics.FillEllipse($creamBrush, $x + $w * 0.55, $y + $h * 0.75, $h * 0.2, $h * 0.2)
    
    # Tank (bottom)
    $x = $size * 0.32
    $y = $size * 0.68
    $w = $size * 0.36
    $h = $size * 0.14
    $graphics.FillRectangle($creamBrush, $x, $y + $h * 0.6, $w, $h * 0.35)
    $points = @(
        [System.Drawing.PointF]::new($x + $w * 0.1, $y + $h * 0.6),
        [System.Drawing.PointF]::new($x + $w * 0.9, $y + $h * 0.6),
        [System.Drawing.PointF]::new($x + $w * 0.85, $y + $h * 0.35),
        [System.Drawing.PointF]::new($x + $w * 0.15, $y + $h * 0.35)
    )
    $graphics.FillPolygon($creamBrush, $points)
    $graphics.FillRectangle($creamBrush, $x + $w * 0.35, $y + $h * 0.15, $w * 0.35, $h * 0.25)
    $graphics.FillRectangle($creamBrush, $x + $w * 0.65, $y + $h * 0.22, $w * 0.35, $h * 0.1)
    
    $creamBrush.Dispose()
    $circlePath.Dispose()
    $graphics.Dispose()
    
    return $bmp
}

# Create icon sizes
Write-Host "Creating military vehicle recognition icon..." -ForegroundColor Yellow

$sizes = @(16, 32, 48, 64, 128, 256)
$bitmaps = @()

foreach ($size in $sizes) {
    Write-Host "  Creating ${size}x${size} icon..." -ForegroundColor Gray
    $bitmaps += Create-IconBitmap -size $size
}

# Save as PNG (largest size for preview)
Write-Host "Saving preview image..." -ForegroundColor Yellow
$bitmaps[-1].Save("main_icon_preview.png", [System.Drawing.Imaging.ImageFormat]::Png)

# Create .ico file from the 64x64
Write-Host "Creating main.ico file..." -ForegroundColor Yellow

$icon64 = $bitmaps[3]
$iconPath = "main.ico"

# Convert to icon
$hIcon = $icon64.GetHicon()
$icon = [System.Drawing.Icon]::FromHandle($hIcon)

# Save icon
$fileStream = [System.IO.File]::Create($iconPath)
$icon.Save($fileStream)
$fileStream.Close()

# Clean up
$icon.Dispose()
foreach ($bmp in $bitmaps) {
    $bmp.Dispose()
}

Write-Host "? Icon created: main.ico" -ForegroundColor Green
Write-Host "? Preview saved: main_icon_preview.png" -ForegroundColor Green
Write-Host ""
Write-Host "Military vehicle recognition icon ready!" -ForegroundColor Cyan
Write-Host "  - Top-left: HMMWV/Truck (brown section)" -ForegroundColor Gray
Write-Host "  - Top-right: Apache/Helicopter (dark green section)" -ForegroundColor Gray
Write-Host "  - Bottom: M1 Abrams/Tank (light green section)" -ForegroundColor Gray
