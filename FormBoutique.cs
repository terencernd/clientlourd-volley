using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormBoutique : Form
    {
        private readonly Utilisateur _user;
        private readonly List<LigneCommande> _panier = new List<LigneCommande>();

        public FormBoutique(Utilisateur user)
        {
            InitializeComponent();
            _user = user;
        }

        private void FormBoutique_Load(object? sender, EventArgs e)
        {
            // Choisir la catégorie "Toutes" déclenche le chargement des produits
            ChargerCategories();
            AfficherPanier();
        }

        private void ChargerCategories()
        {
            cboCategorie.Items.Clear();
            cboCategorie.Items.Add("Toutes");
            foreach (var categorie in Categorie.GetAll())
            {
                cboCategorie.Items.Add(categorie);
            }
            cboCategorie.SelectedIndex = 0;
        }

        private void CboCategorie_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ChargerProduits();
        }

        private void ChargerProduits()
        {
            try
            {
                gridProduits.DataSource = cboCategorie.SelectedItem is Categorie categorie
                    ? Produit.GetByCategorie(categorie.Id)
                    : Produit.GetAll();

                Ui.Colonnes(gridProduits, ("Nom", "Produit"), ("NomCategorie", "Catégorie"), ("Prix", "Prix"), ("Stock", "Stock"));
                Ui.FormatPrix(gridProduits, "Prix");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger les produits : " + ex.Message);
            }
        }

        // Produits en rupture de stock affichés en gris
        private void GridProduits_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow ligne in gridProduits.Rows)
            {
                if (ligne.DataBoundItem is Produit p && p.EstRupture())
                {
                    ligne.DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        private void AfficherPanier()
        {
            gridPanier.DataSource = null;
            gridPanier.DataSource = _panier.ToList();
            Ui.Colonnes(gridPanier, ("NomProduit", "Produit"), ("Quantite", "Qté"), ("SousTotal", "Sous-total"));
            Ui.FormatPrix(gridPanier, "SousTotal");

            double total = _panier.Sum(l => l.SousTotal);
            lblTotal.Text = "Total : " + total.ToString("0.00") + " €";
        }

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            if (gridProduits.CurrentRow?.DataBoundItem is not Produit produit)
            {
                Ui.Erreur("Sélectionnez un produit.");
                return;
            }

            int quantite = (int)nudQuantite.Value;
            LigneCommande? ligne = _panier.FirstOrDefault(l => l.ProduitId == produit.Id);
            int dejaDansPanier = ligne == null ? 0 : ligne.Quantite;

            if (dejaDansPanier + quantite > produit.Stock)
            {
                Ui.Erreur("Stock insuffisant : il reste " + produit.Stock + " « " + produit.Nom + " ».");
                return;
            }

            if (ligne == null)
            {
                _panier.Add(new LigneCommande
                {
                    ProduitId = produit.Id,
                    NomProduit = produit.Nom,
                    Quantite = quantite,
                    PrixUnitaire = produit.Prix
                });
            }
            else
            {
                ligne.Quantite += quantite;
            }

            nudQuantite.Value = 1;
            AfficherPanier();
        }

        private void BtnRetirer_Click(object? sender, EventArgs e)
        {
            if (gridPanier.CurrentRow?.DataBoundItem is LigneCommande ligne)
            {
                _panier.RemoveAll(l => l.ProduitId == ligne.ProduitId);
                AfficherPanier();
            }
        }

        private void BtnVider_Click(object? sender, EventArgs e)
        {
            if (_panier.Count > 0 && Ui.Confirmer("Vider le panier ?"))
            {
                _panier.Clear();
                AfficherPanier();
            }
        }

        private void BtnCommander_Click(object? sender, EventArgs e)
        {
            if (_panier.Count == 0)
            {
                Ui.Erreur("Votre panier est vide.");
                return;
            }

            double total = _panier.Sum(l => l.SousTotal);
            if (!Ui.Confirmer("Valider la commande pour " + total.ToString("0.00") + " € ?"))
            {
                return;
            }

            try
            {
                int numero = Commande.Creer(_user.Id, _panier);
                Ui.Info("Commande n°" + numero + " enregistrée. Merci !");
                _panier.Clear();
                AfficherPanier();
                ChargerProduits();
            }
            catch (InvalidOperationException ex)
            {
                // Stock modifié entre-temps : rien n'a été enregistré
                Ui.Erreur(ex.Message);
                ChargerProduits();
            }
            catch (Exception ex)
            {
                Ui.Erreur("La commande n'a pas pu être enregistrée : " + ex.Message);
            }
        }
    }
}
