using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    /// <summary>
    /// Client : ses propres commandes. Administrateur : toutes les commandes + changement de statut.
    /// </summary>
    public partial class FormCommandes : Form
    {
        private readonly Utilisateur _user;

        public FormCommandes(Utilisateur user)
        {
            InitializeComponent();
            _user = user;

            if (!_user.EstAdmin())
            {
                this.Text = "FC Moureu - Mes commandes";
                lblTitre.Text = "Mes commandes";
                pnlAdmin.Visible = false;
                this.ClientSize = new Size(gridCommandes.Right + 20, this.ClientSize.Height);
            }
        }

        private void FormCommandes_Load(object? sender, EventArgs e)
        {
            ChargerCommandes();
        }

        private void ChargerCommandes()
        {
            try
            {
                gridCommandes.DataSource = _user.EstAdmin()
                    ? Commande.GetAll()
                    : Commande.GetByClient(_user.Id);

                if (_user.EstAdmin())
                {
                    Ui.Colonnes(gridCommandes, ("Id", "N°"), ("NomClient", "Client"), ("DateCmd", "Date"), ("Montant", "Montant"), ("Statut", "Statut"));
                }
                else
                {
                    Ui.Colonnes(gridCommandes, ("Id", "N°"), ("DateCmd", "Date"), ("Montant", "Montant"), ("Statut", "Statut"));
                }
                Ui.FormatPrix(gridCommandes, "Montant");
                AfficherDetail();
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger les commandes : " + ex.Message);
            }
        }

        private void GridCommandes_SelectionChanged(object? sender, EventArgs e)
        {
            AfficherDetail();
        }

        private void AfficherDetail()
        {
            if (gridCommandes.CurrentRow?.DataBoundItem is not Commande commande)
            {
                gridLignes.DataSource = null;
                return;
            }

            gridLignes.DataSource = Commande.GetLignes(commande.Id);
            Ui.Colonnes(gridLignes, ("NomProduit", "Produit"), ("Quantite", "Quantité"), ("PrixUnitaire", "Prix unitaire"), ("SousTotal", "Sous-total"));
            Ui.FormatPrix(gridLignes, "PrixUnitaire", "SousTotal");

            if (cboStatut.Items.Contains(commande.Statut ?? ""))
            {
                cboStatut.SelectedItem = commande.Statut;
            }
        }

        private void BtnStatut_Click(object? sender, EventArgs e)
        {
            if (gridCommandes.CurrentRow?.DataBoundItem is not Commande commande)
            {
                Ui.Erreur("Sélectionnez une commande.");
                return;
            }
            if (cboStatut.SelectedItem is not string statut)
            {
                Ui.Erreur("Choisissez un statut.");
                return;
            }

            try
            {
                int id = commande.Id;
                Commande.ModifierStatut(id, statut);
                ChargerCommandes();
                SelectionnerCommande(id);
            }
            catch (Exception ex)
            {
                Ui.Erreur("Modification impossible : " + ex.Message);
            }
        }

        private void SelectionnerCommande(int id)
        {
            foreach (DataGridViewRow ligne in gridCommandes.Rows)
            {
                if (ligne.DataBoundItem is Commande c && c.Id == id)
                {
                    gridCommandes.CurrentCell = ligne.Cells["Id"];
                    break;
                }
            }
        }
    }
}
