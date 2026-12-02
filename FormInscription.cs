using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormInscription : Form
    {
        private Label lblTitre = new Label();
        private Label lblNom = new Label();
        private TextBox txtNom = new TextBox();
        private Label lblEmail = new Label();
        private TextBox txtEmail = new TextBox();
        private Label lblMdp = new Label();
        private TextBox txtMdp = new TextBox();
        private Label lblMdp2 = new Label();
        private TextBox txtMdp2 = new TextBox();
        private Button btnInscrire = new Button();
        private Button btnRetour = new Button();
        private Label lblMessage = new Label();

        public FormInscription()
        {
            InitialiserInterface();
        }

        private void InitialiserInterface()
        {
            this.Text = "FC Moureu - Inscription";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitre.Text = "Créer un compte";
            lblTitre.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitre.ForeColor = Color.DarkBlue;
            lblTitre.Location = new Point(100, 20);
            lblTitre.Size = new Size(220, 35);

            lblNom.Text = "Nom :";
            lblNom.Location = new Point(50, 70);
            lblNom.Size = new Size(80, 20);

            txtNom.Location = new Point(50, 90);
            txtNom.Size = new Size(280, 25);

            lblEmail.Text = "Email :";
            lblEmail.Location = new Point(50, 125);
            lblEmail.Size = new Size(80, 20);

            txtEmail.Location = new Point(50, 145);
            txtEmail.Size = new Size(280, 25);

            lblMdp.Text = "Mot de passe :";
            lblMdp.Location = new Point(50, 180);
            lblMdp.Size = new Size(120, 20);

            txtMdp.Location = new Point(50, 200);
            txtMdp.Size = new Size(280, 25);
            txtMdp.PasswordChar = '*';

            lblMdp2.Text = "Confirmer mot de passe :";
            lblMdp2.Location = new Point(50, 235);
            lblMdp2.Size = new Size(180, 20);

            txtMdp2.Location = new Point(50, 255);
            txtMdp2.Size = new Size(280, 25);
            txtMdp2.PasswordChar = '*';

            btnInscrire.Text = "S'inscrire";
            btnInscrire.Location = new Point(50, 305);
            btnInscrire.Size = new Size(130, 35);
            btnInscrire.BackColor = Color.DarkBlue;
            btnInscrire.ForeColor = Color.White;
            btnInscrire.FlatStyle = FlatStyle.Flat;
            btnInscrire.Click += BtnInscrire_Click;

            btnRetour.Text = "Retour";
            btnRetour.Location = new Point(200, 305);
            btnRetour.Size = new Size(130, 35);
            btnRetour.BackColor = Color.Gray;
            btnRetour.ForeColor = Color.White;
            btnRetour.FlatStyle = FlatStyle.Flat;
            btnRetour.Click += BtnRetour_Click;

            lblMessage.Location = new Point(50, 355);
            lblMessage.Size = new Size(280, 20);
            lblMessage.Text = "";

            this.Controls.Add(lblTitre);
            this.Controls.Add(lblNom);
            this.Controls.Add(txtNom);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblMdp);
            this.Controls.Add(txtMdp);
            this.Controls.Add(lblMdp2);
            this.Controls.Add(txtMdp2);
            this.Controls.Add(btnInscrire);
            this.Controls.Add(btnRetour);
            this.Controls.Add(lblMessage);
        }

        private void BtnInscrire_Click(object? sender, EventArgs e)
        {
            string nom = txtNom.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mdp = txtMdp.Text.Trim();
            string mdp2 = txtMdp2.Text.Trim();

            if (nom == "" || email == "" || mdp == "" || mdp2 == "")
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            if (mdp != mdp2)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            bool succes = Utilisateur.Inscrire(nom, email, mdp);

            if (succes)
            {
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Compte créé avec succès !";
                FormConnection formConnection = new FormConnection();
                formConnection.Show();
                this.Close();
            }
            else
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Email déjà utilisé.";
            }
        }

        private void BtnRetour_Click(object? sender, EventArgs e)
        {
            FormConnection formConnection = new FormConnection();
            formConnection.Show();
            this.Close();
        }
    }
}