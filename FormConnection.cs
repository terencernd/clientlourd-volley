using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormConnection : Form
    {
        public FormConnection()
        {
            InitializeComponent();
        }

        private void BtnConnecter_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string mdp = txtMotDePasse.Text;

            if (email == "" || mdp == "")
            {
                AfficherErreur("Veuillez remplir tous les champs.");
                return;
            }

            Utilisateur? user;
            try
            {
                user = Utilisateur.SeConnecter(email, mdp);
            }
            catch (Exception ex)
            {
                AfficherErreur("Erreur de base de données : " + ex.Message);
                return;
            }

            if (user == null)
            {
                AfficherErreur("Email ou mot de passe incorrect.");
                txtMotDePasse.Clear();
                return;
            }

            // On cache la connexion pendant que l'utilisateur travaille.
            // Déconnexion -> on revient ici ; fermeture avec la croix -> on quitte l'application.
            lblMessage.Text = "";
            txtMotDePasse.Clear();
            FormAccueil formAccueil = new FormAccueil(user);
            formAccueil.FormClosed += (s, args) =>
            {
                if (formAccueil.Deconnexion)
                {
                    this.Show();
                    txtMotDePasse.Focus();
                }
                else
                {
                    this.Close();
                }
            };
            this.Hide();
            formAccueil.Show();
        }

        private void BtnInscrire_Click(object? sender, EventArgs e)
        {
            using (FormInscription formInscription = new FormInscription())
            {
                if (formInscription.ShowDialog(this) == DialogResult.OK)
                {
                    txtEmail.Text = formInscription.EmailInscrit;
                    txtMotDePasse.Clear();
                    txtMotDePasse.Focus();
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Compte créé, vous pouvez vous connecter.";
                }
            }
        }

        private void AfficherErreur(string message)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = message;
        }
    }
}
