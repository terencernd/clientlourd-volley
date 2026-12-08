using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormAccueil : Form
    {
        private readonly Utilisateur _user;

        // Vrai si l'utilisateur a cliqué sur "Se déconnecter" (et pas sur la croix)
        public bool Deconnexion { get; private set; }

        public FormAccueil(Utilisateur user)
        {
            InitializeComponent();
            _user = user;

            lblBienvenue.Text = "Bienvenue " + _user.Nom + " !";

            if (_user.EstAdmin())
            {
                lblSousTitre.Text = "Espace administrateur";
                btnCommandes.Text = "Commandes";
            }
            else
            {
                // Un client ne voit pas les boutons d'administration : on raccourcit la fenêtre
                pnlAdmin.Visible = false;
                btnDeconnexion.Top = pnlAdmin.Top + 5;
                this.ClientSize = new Size(this.ClientSize.Width, btnDeconnexion.Bottom + 25);
            }
        }

        private void FormAccueil_Activated(object? sender, EventArgs e)
        {
            MettreAJourAlerteStock();
        }

        private void MettreAJourAlerteStock()
        {
            if (!_user.EstAdmin())
            {
                return;
            }

            try
            {
                int nb = Produit.GetStocksFaibles().Count;
                lblAlerteStock.ForeColor = nb > 0 ? Ui.Rouge : Ui.Vert;
                lblAlerteStock.Text = nb > 0
                    ? "Attention : " + nb + " produit(s) en stock faible ou en rupture"
                    : "Aucun produit en stock faible";
            }
            catch (Exception)
            {
                lblAlerteStock.Text = "";
            }
        }

        private void Ouvrir(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
        }

        private void BtnBoutique_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormBoutique(_user));
        }

        private void BtnCommandes_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormCommandes(_user));
        }

        private void BtnEquipe_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormEquipe(_user));
        }

        private void BtnActualites_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormActualites(_user));
        }

        private void BtnProduits_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormGestionProduits());
        }

        private void BtnUtilisateurs_Click(object? sender, EventArgs e)
        {
            Ouvrir(new FormUtilisateurs(_user));
        }

        private void BtnDeconnexion_Click(object? sender, EventArgs e)
        {
            Deconnexion = true;
            this.Close();
        }
    }
}
