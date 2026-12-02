using System;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public string? MotDePasse { get; set; }
        public string? Role { get; set; }

        public static Utilisateur SeConnecter(string email, string motDePasse)
        {
            string sql = "SELECT Id, Nom, Email, MotDePasse, Role FROM Utilisateurs WHERE Email = @email AND MotDePasse = @mdp";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@mdp", motDePasse);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Utilisateur
                        {
                            Id = reader.GetInt32(0),
                            Nom = reader.GetString(1),
                            Email = reader.GetString(2),
                            MotDePasse = reader.GetString(3),
                            Role = reader.GetString(4)
                        };
                    }
                }
            }
            return null;
        }

        public static bool Inscrire(string nom, string email, string motDePasse)
        {
            try
            {
                string sql = "INSERT INTO Utilisateurs (Nom, Email, MotDePasse, Role) VALUES (@nom, @email, @mdp, 'client')";

                using (var conn = Database.GetConnection())
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@mdp", motDePasse);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}