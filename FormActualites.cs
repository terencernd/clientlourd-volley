using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    /// <summary>Lecture des actualités. L'administrateur peut publier et supprimer.</summary>
    public partial class FormActualites : Form
    {
        private readonly Utilisateur _user;

        public FormActualites(Utilisateur user)
        {
            InitializeComponent();
            _user = user;

            if (!_user.EstAdmin())
            {
                pnlAdmin.Visible = false;
                this.ClientSize = new Size(this.ClientSize.Width, lstActualites.Bottom + 20);
            }
        }

        private void FormActualites_Load(object? sender, EventArgs e)
        {
            ChargerActualites();
        }

        private void ChargerActualites()
        {
            try
            {
                lstActualites.Items.Clear();
                foreach (var actualite in Actualite.GetAll())
                {
                    lstActualites.Items.Add(actualite);
                }
                if (lstActualites.Items.Count > 0)
                {
                    lstActualites.SelectedIndex = 0;
                }
                else
                {
                    txtContenu.Text = "Aucune actualité pour le moment.";
                }
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger les actualités : " + ex.Message);
            }
        }

        private void LstActualites_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtContenu.Text = lstActualites.SelectedItem is Actualite a ? a.Titre + "\r\n\r\n" + a.Contenu : "";
        }

        private void BtnPublier_Click(object? sender, EventArgs e)
        {
            string titre = txtNouveauTitre.Text.Trim();
            string contenu = txtNouveauContenu.Text.Trim();

            if (titre == "" || contenu == "")
            {
                Ui.Erreur("Le titre et le contenu sont obligatoires.");
                return;
            }

            try
            {
                Actualite.Publier(titre, contenu, _user.Id);
                txtNouveauTitre.Clear();
                txtNouveauContenu.Clear();
                ChargerActualites();
                Ui.Info("Actualité publiée.");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Publication impossible : " + ex.Message);
            }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (lstActualites.SelectedItem is not Actualite a)
            {
                Ui.Erreur("Sélectionnez une actualité.");
                return;
            }
            if (!Ui.Confirmer("Supprimer l'actualité « " + a.Titre + " » ?"))
            {
                return;
            }

            try
            {
                Actualite.Supprimer(a.Id);
                ChargerActualites();
            }
            catch (Exception ex)
            {
                Ui.Erreur("Suppression impossible : " + ex.Message);
            }
        }
    }
}
