# FC Moureu – Client lourd C#

Application Windows Forms (.NET) de gestion du club de volley FC Moureu : boutique, commandes, équipe et actualités.

## Lancer l'application

1. Ouvrir `FCMoureu.slnx` dans Visual Studio.
2. Lancer avec **F5**.

La base SQLite est créée automatiquement au premier lancement, avec des données de démonstration, dans :
`%LOCALAPPDATA%\FCMoureu\fcmoureu.db`

Compte administrateur de démonstration :

| Email | Mot de passe |
|---|---|
| admin@fcmoureu.fr | Admin123! |

Un compte client peut être créé avec le bouton **S'inscrire**.

## Fonctionnalités

**Tous les utilisateurs**
- Connexion et inscription (email valide, mot de passe de 8 caractères minimum avec une lettre et un chiffre)
- Boutique : filtre par catégorie, panier, validation de la commande
- Mes commandes : historique et détail de chaque commande
- L'équipe : liste des joueurs et biographie
- Actualités du club

**Administrateur**
- Gestion des produits : ajout, modification, suppression, mise à jour du stock, alerte de stock faible
- Toutes les commandes : détail et changement de statut
- Ajout et suppression de joueurs
- Publication et suppression d'actualités
- Gestion des rôles des utilisateurs

## Organisation du code

| Dossier / fichier | Rôle |
|---|---|
| `Data/Database.cs` | Connexion SQLite, création des tables et données de départ |
| `Data/Securite.cs` | Hachage des mots de passe (PBKDF2 + sel) et contrôles de saisie |
| `Models/` | Classes métier et leurs requêtes SQL (`Produit`, `Commande`, `Utilisateur`…) |
| `Form*.Designer.cs` | Interface des fenêtres (modifiable dans le concepteur graphique de Visual Studio) |
| `Form*.cs` | Code des fenêtres (clics sur les boutons, chargement des données) |
| `Ui.cs` | Méthodes communes : messages, mise en forme des tableaux |

## Sécurité

- Mots de passe hachés avec PBKDF2-SHA256 (100 000 itérations, sel aléatoire), jamais stockés en clair
- Requêtes SQL paramétrées contre les injections SQL
- Fonctions d'administration visibles uniquement pour le rôle `admin`
- Commande enregistrée dans une **transaction** : la commande, ses lignes et la baisse des stocks sont enregistrées ensemble, ou pas du tout
- Clés étrangères activées : un produit déjà commandé ne peut pas être supprimé

## Base de données

`Utilisateurs`, `Categories`, `Produits`, `Commandes`, `LignesCommande`, `Joueurs`, `Actualites`
