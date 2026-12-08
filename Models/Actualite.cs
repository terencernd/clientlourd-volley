using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Actualite
    {
        public int Id { get; set; }
        public string? Titre { get; set; }
        public string? Contenu { get; set; }
        public string? DatePublication { get; set; }
        public int AdminId { get; set; }

        // Texte affiché dans la liste des actualités
        public override string ToString()
        {
            string date = DatePublication != null && DatePublication.Length >= 10 ? DatePublication.Substring(0, 10) : "";
            return date + "  -  " + Titre;
        }

        public static List<Actualite> GetAll()
        {
            var liste = new List<Actualite>();
            string sql = "SELECT Id, Titre, Contenu, DatePublication, AdminId FROM Actualites ORDER BY DatePublication DESC";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Actualite
                    {
                        Id = reader.GetInt32(0),
                        Titre = reader.GetString(1),
                        Contenu = reader.GetString(2),
                        DatePublication = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        AdminId = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                    });
                }
            }
            return liste;
        }

        public static void Publier(string titre, string contenu, int adminId)
        {
            string sql = "INSERT INTO Actualites (Titre, Contenu, AdminId) VALUES (@titre, @contenu, @adminId)";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.AddWithValue("@contenu", contenu);
                cmd.Parameters.AddWithValue("@adminId", adminId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Supprimer(int id)
        {
            string sql = "DELETE FROM Actualites WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}