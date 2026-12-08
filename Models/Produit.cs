using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Produit
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public string? Description { get; set; }
        public double Prix { get; set; }
        public int Stock { get; set; }
        public int SeuilAlerte { get; set; }
        public string? Image { get; set; }
        public int CategorieId { get; set; }
        public string? NomCategorie { get; set; }

        public bool EstStockFaible() { return Stock > 0 && Stock <= SeuilAlerte; }
        public bool EstRupture() { return Stock == 0; }

        private const string SqlSelect =
            "SELECT p.Id, p.Nom, p.Description, p.Prix, p.Stock, p.SeuilAlerte, p.Image, p.CategorieId, c.Nom " +
            "FROM Produits p LEFT JOIN Categories c ON c.Id = p.CategorieId ";

        private static Produit Lire(SqliteDataReader reader)
        {
            return new Produit
            {
                Id = reader.GetInt32(0),
                Nom = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Prix = reader.GetDouble(3),
                Stock = reader.GetInt32(4),
                SeuilAlerte = reader.GetInt32(5),
                Image = reader.IsDBNull(6) ? "" : reader.GetString(6),
                CategorieId = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                NomCategorie = reader.IsDBNull(8) ? "" : reader.GetString(8)
            };
        }

        public static List<Produit> GetAll()
        {
            var liste = new List<Produit>();

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(SqlSelect + "ORDER BY p.Nom", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(Lire(reader));
                }
            }
            return liste;
        }

        public static List<Produit> GetByCategorie(int categorieId)
        {
            var liste = new List<Produit>();

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(SqlSelect + "WHERE p.CategorieId = @cat ORDER BY p.Nom", conn))
            {
                cmd.Parameters.AddWithValue("@cat", categorieId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(Lire(reader));
                    }
                }
            }
            return liste;
        }

        public static List<Produit> GetStocksFaibles()
        {
            var liste = new List<Produit>();

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(SqlSelect + "WHERE p.Stock <= p.SeuilAlerte ORDER BY p.Stock ASC", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(Lire(reader));
                }
            }
            return liste;
        }

        public static void MettreAJourStock(int id, int nouveauStock)
        {
            if (nouveauStock < 0)
            {
                throw new ArgumentException("Le stock ne peut pas être négatif.");
            }

            string sql = "UPDATE Produits SET Stock = @stock WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@stock", nouveauStock);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Ajouter(Produit p)
        {
            string sql = "INSERT INTO Produits (Nom, Description, Prix, Stock, SeuilAlerte, Image, CategorieId) " +
                         "VALUES (@nom, @desc, @prix, @stock, @seuil, @image, @cat)";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                RemplirParametres(cmd, p);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Modifier(Produit p)
        {
            string sql = "UPDATE Produits SET Nom = @nom, Description = @desc, Prix = @prix, Stock = @stock, " +
                         "SeuilAlerte = @seuil, Image = @image, CategorieId = @cat WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                RemplirParametres(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Supprime un produit. Lève une SqliteException s'il figure déjà dans une commande.</summary>
        public static void Supprimer(int id)
        {
            string sql = "DELETE FROM Produits WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void RemplirParametres(SqliteCommand cmd, Produit p)
        {
            // SQLite refuse un paramètre null : on envoie DBNull.Value à la place
            cmd.Parameters.AddWithValue("@nom", p.Nom ?? "");
            cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@prix", p.Prix);
            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.Parameters.AddWithValue("@seuil", p.SeuilAlerte);
            cmd.Parameters.AddWithValue("@image", (object?)p.Image ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cat", p.CategorieId > 0 ? (object)p.CategorieId : DBNull.Value);
        }
    }
}
