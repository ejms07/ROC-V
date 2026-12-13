using ROC.Helpers;
using System;
using System.Windows.Forms;

namespace ROC
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Form1 mainForm = new Form1();
            IconHelper.SetFormIcon(mainForm);
            Application.Run(mainForm);
        }
    }
}
