using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using FCMoureu.Models;

namespace FCMoureu
{
    /// <summary>Administration : ajout, modification, suppression des produits et mise à jour du stock.</summary>
    public partial class FormGestionProduits : Form
    {
        public FormGestionProduits()
        {
            InitializeComponent();
        }

        private void FormGestionProduits_Load(object? sender, EventArgs e)
        {
            ChargerCategories();
            ChargerProduits();
        }

        private void ChargerCategories()
        {
            cboCategorie.Items.Clear();
            foreach (var categorie in Categorie.GetAll())
            {
                cboCategorie.Items.Add(categorie);
            }
        }

        private void ChargerProduits(int idASelectionner = 0)
        {
            try
            {
                gridProduits.DataSource = Produit.GetAll();
                Ui.Colonnes(gridProduits, ("Id", "N°"), ("Nom", "Produit"), ("NomCategorie", "Catégorie"),
                    ("Prix", "Prix"), ("Stock", "Stock"), ("SeuilAlerte", "Seuil"));
                Ui.FormatPrix(gridProduits, "Prix");
                gridProduits.Columns["Id"].FillWeight = 30;

                int nbFaibles = Produit.GetStocksFaibles().Count;
                lblAlerte.ForeColor = nbFaibles > 0 ? Ui.Rouge : Ui.Vert;
                lblAlerte.Text = nbFaibles > 0
                    ? nbFaibles + " produit(s) en stock faible (orange) ou en rupture (rouge)"
                    : "Tous les stocks sont suffisants";

                if (idASelectionner > 0)
                {
                    foreach (DataGridViewRow ligne in gridProduits.Rows)
                    {
                        if (ligne.DataBoundItem is Produit p && p.Id == idASelectionner)
                        {
                            gridProduits.CurrentCell = ligne.Cells["Nom"];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger les produits : " + ex.Message);
            }
        }

        // Rupture en rouge, stock faible en orange
        private void GridProduits_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow ligne in gridProduits.Rows)
            {
                if (ligne.DataBoundItem is not Produit p) continue;

                if (p.EstRupture())
                {
                    ligne.DefaultCellStyle.BackColor = Color.MistyRose;
                    ligne.DefaultCellStyle.ForeColor = Ui.Rouge;
                }
                else if (p.EstStockFaible())
                {
                    ligne.DefaultCellStyle.BackColor = Color.LightYellow;
                    ligne.DefaultCellStyle.ForeColor = Ui.Orange;
                }
            }
        }

        private Produit? ProduitSelectionne()
        {
            return gridProduits.CurrentRow?.DataBoundItem as Produit;
        }

        private void GridProduits_SelectionChanged(object? sender, EventArgs e)
        {
            Produit? p = ProduitSelectionne();
            if (p == null) return;

            txtNom.Text = p.Nom;
            txtDescription.Text = p.Description;
            nudPrix.Value = Math.Min(nudPrix.Maximum, (decimal)p.Prix);
            nudStock.Value = Math.Min(nudStock.Maximum, p.Stock);
            nudSeuil.Value = Math.Min(nudSeuil.Maximum, p.SeuilAlerte);

            cboCategorie.SelectedIndex = -1;
            foreach (Categorie c in cboCategorie.Items)
            {
                if (c.Id == p.CategorieId)
                {
                    cboCategorie.SelectedItem = c;
                    break;
                }
            }
        }

        /// <summary>Lit les champs du formulaire. Renvoie null si la saisie est incorrecte.</summary>
        private Produit? LireChamps()
        {
            string nom = txtNom.Text.Trim();
            if (nom == "")
            {
                Ui.Erreur("Le nom du produit est obligatoire.");
                return null;
            }
            if (cboCategorie.SelectedItem is not Categorie categorie)
            {
                Ui.Erreur("Choisissez une catégorie.");
                return null;
            }
            if (nudPrix.Value <= 0)
            {
                Ui.Erreur("Le prix doit être supérieur à 0.");
                return null;
            }

            return new Produit
            {
                Nom = nom,
                Description = txtDescription.Text.Trim(),
                Prix = (double)nudPrix.Value,
                Stock = (int)nudStock.Value,
                SeuilAlerte = (int)nudSeuil.Value,
                CategorieId = categorie.Id
            };
        }

        private void BtnNouveau_Click(object? sender, EventArgs e)
        {
            gridProduits.ClearSelection();
            txtNom.Clear();
            txtDescription.Clear();
            nudPrix.Value = 0;
            nudStock.Value = 0;
            nudSeuil.Value = 5;
            cboCategorie.SelectedIndex = -1;
            txtNom.Focus();
        }

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            Produit? p = LireChamps();
            if (p == null) return;

            try
            {
                Produit.Ajouter(p);
                Ui.Info("Produit ajouté.");
                ChargerProduits();
            }
            catch (Exception ex)
            {
                Ui.Erreur("Ajout impossible : " + ex.Message);
            }
        }

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            Produit? selection = ProduitSelectionne();
            if (selection == null)
            {
                Ui.Erreur("Sélectionnez un produit à modifier.");
                return;
            }

            Produit? p = LireChamps();
            if (p == null) return;
            p.Id = selection.Id;
            p.Image = selection.Image;

            try
            {
                Produit.Modifier(p);
                ChargerProduits(p.Id);
                Ui.Info("Produit modifié.");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Modification impossible : " + ex.Message);
            }
        }

        private void BtnStock_Click(object? sender, EventArgs e)
        {
            Produit? p = ProduitSelectionne();
            if (p == null)
            {
                Ui.Erreur("Sélectionnez un produit.");
                return;
            }

            int nouveauStock = (int)nudStock.Value;
            try
            {
                Produit.MettreAJourStock(p.Id, nouveauStock);
                ChargerProduits(p.Id);
                Ui.Info("Stock de « " + p.Nom + " » mis à jour : " + nouveauStock + ".");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Mise à jour impossible : " + ex.Message);
            }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            Produit? p = ProduitSelectionne();
            if (p == null)
            {
                Ui.Erreur("Sélectionnez un produit à supprimer.");
                return;
            }
            if (!Ui.Confirmer("Supprimer définitivement « " + p.Nom + " » ?"))
            {
                return;
            }

            try
            {
                Produit.Supprimer(p.Id);
                ChargerProduits();
                BtnNouveau_Click(null, EventArgs.Empty);
            }
            catch (SqliteException)
            {
                // Clé étrangère : le produit apparaît dans une commande
                Ui.Erreur("Ce produit figure dans au moins une commande : il ne peut pas être supprimé.\n" +
                          "Mettez plutôt son stock à 0.");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Suppression impossible : " + ex.Message);
            }
        }
    }
}
