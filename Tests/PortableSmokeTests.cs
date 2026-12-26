using System;
using System.Drawing;
using System.IO;
using ROC.Data;
using ROC.Helpers;

internal static class PortableSmokeTests
{
    private static void Main()
    {
        var assembly = typeof(DatabaseManager).Assembly;
        if (assembly.Location != "")
            throw new Exception("Test must run as a single-file bundle.");

        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        if (Directory.Exists(dataDirectory))
            throw new Exception("Run this smoke test in a clean, dedicated directory.");

        using (var iconStream = assembly.GetManifestResourceStream("ROC.Assets.ROC-V.ico"))
        using (var icon = new Icon(iconStream ?? throw new Exception("Bundled icon is missing.")))
        using (var imageStream = assembly.GetManifestResourceStream("ROC.Assets.paypal-qr.png"))
        using (var image = Image.FromStream(imageStream ?? throw new Exception("Bundled QR image is missing.")))
        using (var guide = assembly.GetManifestResourceStream("ROC.Assets.UserGuide.html"))
        {
            if (icon.Width == 0 || image.Width == 0 || guide == null || guide.Length == 0)
                throw new Exception("Bundled resources could not be loaded.");
        }

        using (var iconBitmap = IconHelper.GetApplicationIcon().ToBitmap())
            if (iconBitmap.Width == 0)
                throw new Exception("Application icon could not be loaded.");

        new DatabaseManager();
        if (!File.Exists(Path.Combine(dataDirectory, "rocv.db")))
            throw new Exception("SQLite database was not created beside the executable.");

        Console.WriteLine("Single-file resources and SQLite smoke test passed.");
    }
}
