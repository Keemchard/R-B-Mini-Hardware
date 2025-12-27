//namespace RBMiniHardwareSalesSystem
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            // To customize application configuration such as set high DPI settings or default font,
//            // see https://aka.ms/applicationconfiguration.
//            ApplicationConfiguration.Initialize();
//            Application.Run(new FrmLogin());
//        }
//    }
//}

using System;
using System.IO;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Path to the original database included with your app
            string sourceDbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RBMiniHardware.accdb");

            // Destination folder in the user's Documents
            string appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RBMiniHardwareSalesSystem"
            );

            // Destination path for the database
            string dbPath = Path.Combine(appDataFolder, "RBMiniHardware.accdb");

            // Create folder if it doesn't exist
            if (!Directory.Exists(appDataFolder))
            {
                Directory.CreateDirectory(appDataFolder);
            }

            // Copy database if it doesn't exist
            if (!File.Exists(dbPath))
            {
                File.Copy(sourceDbPath, dbPath, true);
            }

            // Initialize application
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}
