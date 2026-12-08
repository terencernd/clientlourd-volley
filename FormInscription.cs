using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Data;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormInscription : Form
    {
        // Email du compte créé, renvoyé au formulaire de connexion
        public string EmailInscrit { get; private set; } = "";

        public FormInscription()
        {
            InitializeComponent();
        }

        private void BtnInscrire_Click(object? sender, EventArgs e)
        {
            string nom = txtNom.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mdp = txtMdp.Text;
            string mdp2 = txtMdp2.Text;

            if (nom == "" || email == "" || mdp == "" || mdp2 == "")
            {
                AfficherErreur("Veuillez remplir tous les champs.");
                return;
            }

            if (!Securite.EmailValide(email))
            {
                AfficherErreur("L'adresse email n'est pas valide.");
                return;
            }

            if (!Securite.MotDePasseValide(mdp))
            {
                AfficherErreur("8 caractères minimum, avec une lettre et un chiffre.");
                return;
            }

            if (mdp != mdp2)
            {
                AfficherErreur("Les mots de passe ne correspondent pas.");
                return;
            }

            bool succes;
            try
            {
                succes = Utilisateur.Inscrire(nom, email, mdp);
            }
            catch (Exception ex)
            {
                AfficherErreur("Erreur de base de données : " + ex.Message);
                return;
            }

            if (succes)
            {
                EmailInscrit = email;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                AfficherErreur("Email déjà utilisé.");
            }
        }

        private void BtnRetour_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AfficherErreur(string message)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = message;
        }
    }
}
