////using System.Data.OleDb;

////namespace RBMiniHardwareSalesSystem
////{
////    class Database
////    {
////        public static OleDbConnection GetConnection()
////        {
////            return new OleDbConnection(
////                @"Provider=Microsoft.ACE.OLEDB.12.0;
////                  Data Source=C:\Users\Keemchard Tamio\Desktop\RBMiniHardwareProj\RBMiniHardwareSalesSystem\RBMiniHardware.accdb");
////        }
////    }
////}


//using System.Data.OleDb;
//using System.IO;

//namespace RBMiniHardwareSalesSystem
//{
//    class Database
//    {
//        public static OleDbConnection GetConnection()
//        {
//            // Persistent folder
//            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RBMiniHardwareSalesSystem");
//            Directory.CreateDirectory(folderPath);

//            // Database file path
//            string dbPath = Path.Combine(folderPath, "RBMiniHardware.accdb");

//            return new OleDbConnection(
//                $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}");
//        }
//    }
//}


using System.Data.OleDb;
using System.IO;

namespace RBMiniHardwareSalesSystem
{
    class Database
    {
        private static string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "RBMiniHardwareSalesSystem",
            "RBMiniHardware.accdb"
        );

        public static OleDbConnection GetConnection()
        {
            return new OleDbConnection($@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}");
        }
    }
}
