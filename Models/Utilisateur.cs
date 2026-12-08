using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }

        public bool EstAdmin()
        {
            return Role == "admin";
        }

        /// <summary>Renvoie l'utilisateur si l'email et le mot de passe sont corrects, sinon null.</summary>
        public static Utilisateur? SeConnecter(string email, string motDePasse)
        {
            string sql = "SELECT Id, Nom, Email, MotDePasse, Role FROM Utilisateurs WHERE Email = @email";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read() && Securite.VerifierMotDePasse(motDePasse, reader.GetString(3)))
                    {
                        return new Utilisateur
                        {
                            Id = reader.GetInt32(0),
                            Nom = reader.GetString(1),
                            Email = reader.GetString(2),
                            Role = reader.GetString(4)
                        };
                    }
                }
            }
            return null;
        }

        public static bool EmailExiste(string email)
        {
            string sql = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = @email";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);
                long nb = (long)(cmd.ExecuteScalar() ?? 0L);
                return nb > 0;
            }
        }

        public static bool Inscrire(string nom, string email, string motDePasse)
        {
            if (EmailExiste(email))
            {
                return false;
            }

            string sql = "INSERT INTO Utilisateurs (Nom, Email, MotDePasse, Role) VALUES (@nom, @email, @mdp, 'client')";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@mdp", Securite.HacherMotDePasse(motDePasse));
                cmd.ExecuteNonQuery();
            }
            return true;
        }

        public static List<Utilisateur> GetAll()
        {
            var liste = new List<Utilisateur>();
            string sql = "SELECT Id, Nom, Email, Role FROM Utilisateurs ORDER BY Nom";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Utilisateur
                    {
                        Id = reader.GetInt32(0),
                        Nom = reader.GetString(1),
                        Email = reader.GetString(2),
                        Role = reader.GetString(3)
                    });
                }
            }
            return liste;
        }

        public static void ModifierRole(int id, string role)
        {
            string sql = "UPDATE Utilisateurs SET Role = @role WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
