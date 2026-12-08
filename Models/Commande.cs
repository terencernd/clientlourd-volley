using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FCMoureu.Data;

namespace FCMoureu.Models
{
    public class Commande
    {
        public static readonly string[] Statuts = { "En attente", "Payée", "Expédiée", "Livrée", "Annulée" };

        public int Id { get; set; }
        public int ClientId { get; set; }
        public string? NomClient { get; set; }
        public double Montant { get; set; }
        public string? Statut { get; set; }
        public string? DateCmd { get; set; }

        private const string SqlSelect =
            "SELECT c.Id, c.ClientId, u.Nom, c.Montant, c.Statut, c.DateCmd " +
            "FROM Commandes c JOIN Utilisateurs u ON u.Id = c.ClientId ";

        private static List<Commande> Lister(SqliteCommand cmd)
        {
            var liste = new List<Commande>();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    liste.Add(new Commande
                    {
                        Id = reader.GetInt32(0),
                        ClientId = reader.GetInt32(1),
                        NomClient = reader.GetString(2),
                        Montant = reader.GetDouble(3),
                        Statut = reader.GetString(4),
                        DateCmd = reader.IsDBNull(5) ? "" : reader.GetString(5)
                    });
                }
            }
            return liste;
        }

        public static List<Commande> GetAll()
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(SqlSelect + "ORDER BY c.DateCmd DESC", conn))
            {
                return Lister(cmd);
            }
        }

        public static List<Commande> GetByClient(int clientId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(SqlSelect + "WHERE c.ClientId = @client ORDER BY c.DateCmd DESC", conn))
            {
                cmd.Parameters.AddWithValue("@client", clientId);
                return Lister(cmd);
            }
        }

        public static List<LigneCommande> GetLignes(int commandeId)
        {
            var liste = new List<LigneCommande>();
            string sql = "SELECT l.ProduitId, p.Nom, l.Quantite, l.PrixUnitaire " +
                         "FROM LignesCommande l JOIN Produits p ON p.Id = l.ProduitId WHERE l.CommandeId = @id";

            using (var conn = Database.GetConnection())
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", commandeId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new LigneCommande
                        {
                            ProduitId = reader.GetInt32(0),
                            NomProduit = reader.GetString(1),
                            Quantite = reader.GetInt32(2),
                            PrixUnitaire = reader.GetDouble(3)
                        });
                    }
                }
            }
            return liste;
        }

        /// <summary>
        /// Enregistre une commande à partir du panier, dans une transaction :
        /// soit tout est enregistré (commande, lignes, baisse des stocks), soit rien.
        /// Renvoie le numéro de la commande créée.
        /// </summary>
        public static int Creer(int clientId, List<LigneCommande> panier)
        {
            if (panier.Count == 0)
            {
                throw new InvalidOperationException("Le panier est vide.");
            }

            double montant = 0;
            foreach (var ligne in panier)
            {
                montant += ligne.SousTotal;
            }

            using (var conn = Database.GetConnection())
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    // 1. Baisse du stock, seulement s'il en reste assez
                    foreach (var ligne in panier)
                    {
                        using (var cmd = new SqliteCommand(
                            "UPDATE Produits SET Stock = Stock - @qte WHERE Id = @id AND Stock >= @qte", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qte", ligne.Quantite);
                            cmd.Parameters.AddWithValue("@id", ligne.ProduitId);
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException("Stock insuffisant pour « " + ligne.NomProduit + " ».");
                            }
                        }
                    }

                    // 2. Création de la commande
                    int commandeId;
                    using (var cmd = new SqliteCommand(
                        "INSERT INTO Commandes (ClientId, Montant, Statut) VALUES (@client, @montant, 'En attente'); SELECT last_insert_rowid();",
                        conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@client", clientId);
                        cmd.Parameters.AddWithValue("@montant", montant);
                        commandeId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3. Lignes de la commande
                    foreach (var ligne in panier)
                    {
                        using (var cmd = new SqliteCommand(
                            "INSERT INTO LignesCommande (CommandeId, ProduitId, Quantite, PrixUnitaire) VALUES (@cmd, @prod, @qte, @prix)",
                            conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@cmd", commandeId);
                            cmd.Parameters.AddWithValue("@prod", ligne.ProduitId);
                            cmd.Parameters.AddWithValue("@qte", ligne.Quantite);
                            cmd.Parameters.AddWithValue("@prix", ligne.PrixUnitaire);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return commandeId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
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
