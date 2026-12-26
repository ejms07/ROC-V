using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ROC.Helpers
{
    public static class IconHelper
    {
        private static Icon _applicationIcon;

        public static Icon GetApplicationIcon()
        {
            if (_applicationIcon == null)
            {
                _applicationIcon = LoadIconFromFile();
            }
            return _applicationIcon;
        }

        private static Icon LoadIconFromFile()
        {
            try
            {
                // Try to load from the ROC-V.ico file in the application directory
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                string iconPath = Path.Combine(appPath, "ROC-V.ico");

                if (File.Exists(iconPath))
                {
                    return new Icon(iconPath);
                }

                // Fallback: try main.ico for backward compatibility
                iconPath = Path.Combine(appPath, "main.ico");
                if (File.Exists(iconPath))
                {
                    return new Icon(iconPath);
                }

                using (Stream icon = typeof(IconHelper).Assembly.GetManifestResourceStream("ROC.Assets.ROC-V.ico"))
                {
                    if (icon != null)
                        return new Icon(icon);
                }

                // Try relative to executable
                string exePath = Path.GetDirectoryName(Application.ExecutablePath);
                iconPath = Path.Combine(exePath, "ROC-V.ico");

                if (File.Exists(iconPath))
                {
                    return new Icon(iconPath);
                }

                // If still not found, create a simple default icon
                return CreateDefaultIcon();
            }
            catch (Exception)
            {
                return CreateDefaultIcon();
            }
        }

        private static Icon CreateDefaultIcon()
        {
            // Create a simple default icon if ROC-V.ico is not found
            int size = 32;
            using (Bitmap bmp = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.DarkBlue);
                    using (Font font = new Font("Arial", 10, FontStyle.Bold))
                    {
                        g.DrawString("ROC", font, Brushes.White, 2, 8);
                    }
                }
                IntPtr hIcon = bmp.GetHicon();
                return Icon.FromHandle(hIcon);
            }
        }

        public static void SetFormIcon(Form form)
        {
            try
            {
                form.Icon = GetApplicationIcon();
            }
            catch
            {
                // If icon loading fails, use default
            }
        }

        /// <summary>
        /// Opens the User Guide HTML in the default browser
        /// </summary>
        public static void ShowUserGuide()
        {
            try
            {
                string appDirectory = Path.GetDirectoryName(Application.ExecutablePath);
                if (string.IsNullOrEmpty(appDirectory))
                    appDirectory = AppDomain.CurrentDomain.BaseDirectory;

                string userGuideHtml = Path.Combine(appDirectory, "UserGuide.html");

                if (File.Exists(userGuideHtml))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = userGuideHtml,
                        UseShellExecute = true
                    });
                }
                else
                {
                    // Fallback to markdown
                    string userGuideMd = Path.Combine(appDirectory, "USER_GUIDE.md");
                    if (File.Exists(userGuideMd))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = userGuideMd,
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        using (Stream guide = typeof(IconHelper).Assembly.GetManifestResourceStream("ROC.Assets.UserGuide.html"))
                        {
                            if (guide == null)
                                throw new FileNotFoundException("The bundled user guide was not found.");

                            string directory = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ROC-V", "Help");
                            Directory.CreateDirectory(directory);
                            string bundledGuide = Path.Combine(directory, "UserGuide.html");
                            using (var output = File.Create(bundledGuide))
                                guide.CopyTo(output);
                            Process.Start(new ProcessStartInfo { FileName = bundledGuide, UseShellExecute = true });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error opening User Guide: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
