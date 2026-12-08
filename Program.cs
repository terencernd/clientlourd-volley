using System;
using System.Windows.Forms;
using FCMoureu.Data;

namespace FCMoureu
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());

            try
            {
                Database.Initialiser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'ouvrir la base de données :\n" + ex.Message,
                    "FC Moureu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormConnection());
        }
    }
}
