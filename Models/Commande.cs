using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Commande
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public double Montant { get; set; }
        public string? Statut { get; set; }
        public string? DateCmd { get; set; }

        public static List<Commande> GetAll()
        {
            var liste = new List<Commande>();
            string sql = "SELECT Id, ClientId, Montant, Statut, DateCmd FROM Commandes ORDER BY DateCmd DESC";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Commande
                    {
                        Id = reader.GetInt32(0),
                        ClientId = reader.GetInt32(1),
                        Montant = reader.GetDouble(2),
                        Statut = reader.GetString(3),
                        DateCmd = reader.IsDBNull(4) ? "" : reader.GetString(4)
                    });
                }
            }
            return liste;
        }

        public static void ModifierStatut(int id, string statut)
        {
            string sql = "UPDATE Commandes SET Statut = @statut WHERE Id = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}