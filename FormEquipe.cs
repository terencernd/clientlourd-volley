using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    /// <summary>Liste des joueurs. L'administrateur peut ajouter et supprimer des joueurs.</summary>
    public partial class FormEquipe : Form
    {
        private readonly Utilisateur _user;

        public FormEquipe(Utilisateur user)
        {
            InitializeComponent();
            _user = user;

            if (!_user.EstAdmin())
            {
                pnlAdmin.Visible = false;
                this.ClientSize = new Size(this.ClientSize.Width, gridJoueurs.Bottom + 20);
            }
        }

        private void FormEquipe_Load(object? sender, EventArgs e)
        {
            ChargerJoueurs();
        }

        private void ChargerJoueurs()
        {
            try
            {
                gridJoueurs.DataSource = Joueur.GetAll();
                Ui.Colonnes(gridJoueurs, ("Numero", "N°"), ("Prenom", "Prénom"), ("Nom", "Nom"), ("Poste", "Poste"));
                gridJoueurs.Columns["Numero"].FillWeight = 30;
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger l'équipe : " + ex.Message);
            }
        }

        private void GridJoueurs_SelectionChanged(object? sender, EventArgs e)
        {
            txtBiographie.Text = gridJoueurs.CurrentRow?.DataBoundItem is Joueur j ? j.Biographie : "";
        }

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            string nom = txtNom.Text.Trim();
            string prenom = txtPrenom.Text.Trim();
            int numero = (int)nudNumero.Value;

            if (nom == "" || prenom == "" || cboPoste.SelectedItem is not string poste)
            {
                Ui.Erreur("Le nom, le prénom et le poste sont obligatoires.");
                return;
            }

            try
            {
                if (Joueur.NumeroPris(numero))
                {
                    Ui.Erreur("Le numéro " + numero + " est déjà porté par un autre joueur.");
                    return;
                }

                Joueur.Ajouter(new Joueur
                {
                    Nom = nom,
                    Prenom = prenom,
                    Numero = numero,
                    Poste = poste,
                    Biographie = txtNouvelleBio.Text.Trim()
                });

                txtNom.Clear();
                txtPrenom.Clear();
                txtNouvelleBio.Clear();
                cboPoste.SelectedIndex = -1;
                ChargerJoueurs();
                Ui.Info(prenom + " " + nom + " a été ajouté à l'équipe.");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Ajout impossible : " + ex.Message);
            }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (gridJoueurs.CurrentRow?.DataBoundItem is not Joueur j)
            {
                Ui.Erreur("Sélectionnez un joueur.");
                return;
            }
            if (!Ui.Confirmer("Retirer " + j.Prenom + " " + j.Nom + " de l'équipe ?"))
            {
                return;
            }

            try
            {
                Joueur.Supprimer(j.Id);
                ChargerJoueurs();
            }
            catch (Exception ex)
            {
                Ui.Erreur("Suppression impossible : " + ex.Message);
            }
        }
    }
}
