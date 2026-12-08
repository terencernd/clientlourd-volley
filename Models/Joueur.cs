using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Joueur
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public string? Prenom { get; set; }
        public int Numero { get; set; }
        public string? Poste { get; set; }
        public string? Photo { get; set; }
        public string? Biographie { get; set; }

        public static readonly string[] Postes = { "Passeur", "Attaquant", "Réceptionneur-attaquant", "Central", "Pointu", "Libéro" };

        public static bool NumeroPris(int numero)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Joueurs WHERE Numero = @num", conn))
            {
                cmd.Parameters.AddWithValue("@num", numero);
                long nb = (long)(cmd.ExecuteScalar() ?? 0L);
                return nb > 0;
            }
        }

        public static List<Joueur> GetAll()
        {
            var liste = new List<Joueur>();
            string sql = "SELECT Id, Nom, Prenom, Numero, Poste, Photo, Biographie FROM Joueurs ORDER BY Numero";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Joueur
                    {
                        Id = reader.GetInt32(0),
                        Nom = reader.GetString(1),
                        Prenom = reader.GetString(2),
                        Numero = reader.GetInt32(3),
                        Poste = reader.GetString(4),
                        Photo = reader.IsDBNull(5) ? "" : reader.GetString(5),
                        Biographie = reader.IsDBNull(6) ? "" : reader.GetString(6)
                    });
                }
            }
            return liste;
        }

        public static void Ajouter(Joueur j)
        {
            string sql = "INSERT INTO Joueurs (Nom, Prenom, Numero, Poste, Photo, Biographie) VALUES (@nom, @prenom, @numero, @poste, @photo, @bio)";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                // SQLite refuse un paramètre null : on envoie DBNull.Value à la place
                cmd.Parameters.AddWithValue("@nom", j.Nom ?? "");
                cmd.Parameters.AddWithValue("@prenom", j.Prenom ?? "");
                cmd.Parameters.AddWithValue("@numero", j.Numero);
                cmd.Parameters.AddWithValue("@poste", j.Poste ?? "");
                cmd.Parameters.AddWithValue("@photo", (object?)j.Photo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bio", (object?)j.Biographie ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Supprimer(int id)
        {
            string sql = "DELETE FROM Joueurs WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}