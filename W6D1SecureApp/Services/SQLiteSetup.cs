using System.IO;

namespace W6D1SecureApp.Services
{
    public static class SQLiteSetup
    {
        public static string GetDatabasePath()
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(folder, "accounts.db");
        }
    }
}