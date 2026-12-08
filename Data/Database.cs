using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FCMoureu.Data
{
    /// <summary>
    /// Accès à la base SQLite. Le fichier est créé automatiquement au premier lancement
    /// dans %LOCALAPPDATA%\FCMoureu\fcmoureu.db, avec des données de démonstration.
    /// </summary>
    public static class Database
    {
        private static readonly string Dossier = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FCMoureu");

        public static readonly string DbPath = Path.Combine(Dossier, "fcmoureu.db");

        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            // SQLite n'active pas les clés étrangères par défaut
            using (var cmd = new SqliteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                cmd.ExecuteNonQuery();
            }
            return conn;
        }

        /// <summary>Crée les tables si elles n'existent pas, puis ajoute les données de départ.</summary>
        public static void Initialiser()
        {
            Directory.CreateDirectory(Dossier);

            string sqlTables = @"
                CREATE TABLE IF NOT EXISTS Utilisateurs (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom         TEXT NOT NULL,
                    Email       TEXT NOT NULL UNIQUE,
                    MotDePasse  TEXT NOT NULL,
                    Role        TEXT NOT NULL DEFAULT 'client'
                );

                CREATE TABLE IF NOT EXISTS Categories (
                    Id   INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom  TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS Produits (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom          TEXT NOT NULL,
                    Description  TEXT,
                    Prix         REAL NOT NULL CHECK (Prix >= 0),
                    Stock        INTEGER NOT NULL DEFAULT 0 CHECK (Stock >= 0),
                    SeuilAlerte  INTEGER NOT NULL DEFAULT 5,
                    Image        TEXT,
                    CategorieId  INTEGER REFERENCES Categories(Id)
                );

                CREATE TABLE IF NOT EXISTS Commandes (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId  INTEGER NOT NULL REFERENCES Utilisateurs(Id),
                    Montant   REAL NOT NULL,
                    Statut    TEXT NOT NULL DEFAULT 'En attente',
                    DateCmd   TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))
                );

                CREATE TABLE IF NOT EXISTS LignesCommande (
                    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    CommandeId    INTEGER NOT NULL REFERENCES Commandes(Id) ON DELETE CASCADE,
                    ProduitId     INTEGER NOT NULL REFERENCES Produits(Id),
                    Quantite      INTEGER NOT NULL CHECK (Quantite > 0),
                    PrixUnitaire  REAL NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Joueurs (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom         TEXT NOT NULL,
                    Prenom      TEXT NOT NULL,
                    Numero      INTEGER NOT NULL,
                    Poste       TEXT NOT NULL,
                    Photo       TEXT,
                    Biographie  TEXT
                );

                CREATE TABLE IF NOT EXISTS Actualites (
                    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titre            TEXT NOT NULL,
                    Contenu          TEXT NOT NULL,
                    DatePublication  TEXT NOT NULL DEFAULT (datetime('now', 'localtime')),
                    AdminId          INTEGER REFERENCES Utilisateurs(Id)
                );";

            using (var conn = GetConnection())
            {
                using (var cmd = new SqliteCommand(sqlTables, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Utilisateurs", conn))
                {
                    long nb = (long)(cmd.ExecuteScalar() ?? 0L);
                    if (nb == 0)
                    {
                        AjouterDonneesDeDepart(conn);
                    }
                }
            }
        }

        private static void AjouterDonneesDeDepart(SqliteConnection conn)
        {
            // Compte administrateur : admin@fcmoureu.fr / Admin123!
            using (var cmd = new SqliteCommand(
                "INSERT INTO Utilisateurs (Nom, Email, MotDePasse, Role) VALUES ('Administrateur', 'admin@fcmoureu.fr', @mdp, 'admin')", conn))
            {
                cmd.Parameters.AddWithValue("@mdp", Securite.HacherMotDePasse("Admin123!"));
                cmd.ExecuteNonQuery();
            }

            string sqlDonnees = @"
                INSERT INTO Categories (Nom) VALUES ('Maillots'), ('Équipement'), ('Accessoires');

                INSERT INTO Produits (Nom, Description, Prix, Stock, SeuilAlerte, CategorieId) VALUES
                    ('Maillot domicile', 'Maillot officiel FC Moureu saison 2026', 45.00, 30, 5, 1),
                    ('Maillot extérieur', 'Maillot blanc extérieur', 45.00, 3, 5, 1),
                    ('Ballon de match', 'Ballon officiel taille 5', 59.90, 12, 3, 2),
                    ('Genouillères', 'Paire de genouillères renforcées', 24.90, 0, 4, 2),
                    ('Gourde', 'Gourde 750 ml aux couleurs du club', 12.50, 50, 10, 3),
                    ('Écharpe', 'Écharpe supporter', 15.00, 8, 5, 3);

                INSERT INTO Joueurs (Nom, Prenom, Numero, Poste, Biographie) VALUES
                    ('Martin', 'Lucas', 1, 'Passeur', 'Capitaine de l''équipe depuis 2024.'),
                    ('Diallo', 'Moussa', 7, 'Attaquant', 'Meilleur marqueur de la saison dernière.'),
                    ('Bernard', 'Hugo', 10, 'Central', 'Formé au club.'),
                    ('Nguyen', 'Théo', 3, 'Libéro', 'Spécialiste de la réception.');

                INSERT INTO Actualites (Titre, Contenu, AdminId) VALUES
                    ('Bienvenue sur l''application FC Moureu', 'Retrouvez ici la boutique, l''équipe et toutes les actualités du club.', 1);";

            using (var cmd = new SqliteCommand(sqlDonnees, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
