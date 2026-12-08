using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string? Nom { get; set; }

        // Texte affiché dans les listes déroulantes
        public override string ToString()
        {
            return Nom ?? "";
        }

        public static List<Categorie> GetAll()
        {
            var liste = new List<Categorie>();
            string sql = "SELECT Id, Nom FROM Categories ORDER BY Nom";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Categorie
                    {
                        Id = reader.GetInt32(0),
                        Nom = reader.GetString(1)
                    });
                }
            }
            return liste;
        }
    }
}
