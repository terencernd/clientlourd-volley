using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace FCMoureu.Data
{
    public class Database
    {
        private static readonly string DbPath = @"C:\Users\teren\fcmoureu.db";
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            MessageBox.Show("Chemin : " + DbPath + "\nExiste : " + File.Exists(DbPath));
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}