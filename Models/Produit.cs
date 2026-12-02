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

        public bool EstStockFaible() { return Stock > 0 && Stock <= SeuilAlerte; }
        public bool EstRupture() { return Stock == 0; }

        public static List<Produit> GetAll()
        {
            var liste = new List<Produit>();
            string sql = "SELECT Id, Nom, Description, Prix, Stock, SeuilAlerte, Image, CategorieId FROM Produits ORDER BY Nom";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Produit
                    {
                        Id = reader.GetInt32(0),
                        Nom = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Prix = reader.GetDouble(3),
                        Stock = reader.GetInt32(4),
                        SeuilAlerte = reader.GetInt32(5),
                        Image = reader.IsDBNull(6) ? "" : reader.GetString(6),
                        CategorieId = reader.IsDBNull(7) ? 0 : reader.GetInt32(7)
                    });
                }
            }
            return liste;
        }

        public static List<Produit> GetStocksFaibles()
        {
            var liste = new List<Produit>();
            string sql = "SELECT Id, Nom, Description, Prix, Stock, SeuilAlerte FROM Produits WHERE Stock <= SeuilAlerte ORDER BY Stock ASC";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Produit
                    {
                        Id = reader.GetInt32(0),
                        Nom = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Prix = reader.GetDouble(3),
                        Stock = reader.GetInt32(4),
                        SeuilAlerte = reader.GetInt32(5)
                    });
                }
            }
            return liste;
        }

        public static void MettreAJourStock(int id, int nouveauStock)
        {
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
            string sql = "INSERT INTO Produits (Nom, Description, Prix, Stock, SeuilAlerte, Image, CategorieId) VALUES (@nom, @desc, @prix, @stock, @seuil, @image, @cat)";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nom", p.Nom);
                cmd.Parameters.AddWithValue("@desc", p.Description);
                cmd.Parameters.AddWithValue("@prix", p.Prix);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                cmd.Parameters.AddWithValue("@seuil", p.SeuilAlerte);
                cmd.Parameters.AddWithValue("@image", p.Image);
                cmd.Parameters.AddWithValue("@cat", p.CategorieId);
                cmd.ExecuteNonQuery();
            }
        }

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
    }
}