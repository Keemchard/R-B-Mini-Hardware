using System.Data.OleDb;

namespace RBMiniHardwareSalesSystem
{
    class Database
    {
        public static OleDbConnection GetConnection()
        {
            return new OleDbConnection(
                @"Provider=Microsoft.ACE.OLEDB.12.0;
                  Data Source=C:\Users\Keemchard Tamio\Desktop\RBMiniHardwareProj\RBMiniHardwareSalesSystem\RBMiniHardware.accdb");
        }
    }
}
