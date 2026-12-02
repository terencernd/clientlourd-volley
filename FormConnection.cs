using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public partial class FormConnection : Form
    {
        private Label lblTitre = new Label();
        private Label lblEmail = new Label();
        private TextBox txtEmail = new TextBox();
        private Label lblMotDePasse = new Label();
        private TextBox txtMotDePasse = new TextBox();
        private Button btnConnecter = new Button();
        private Button btnInscrire = new Button();
        private Label lblMessage = new Label();

        public FormConnection()
        {
            InitializeComponent();
            InitialiserInterface();
        }

        private void InitialiserInterface()
        {
            this.Text = "FC Moureu - Connexion";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitre.Text = "FC Moureu";
            lblTitre.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitre.ForeColor = Color.DarkBlue;
            lblTitre.Location = new Point(120, 20);
            lblTitre.Size = new Size(200, 40);

            lblEmail.Text = "Email :";
            lblEmail.Location = new Point(50, 80);
            lblEmail.Size = new Size(80, 20);

            txtEmail.Location = new Point(50, 100);
            txtEmail.Size = new Size(280, 25);

            lblMotDePasse.Text = "Mot de passe :";
            lblMotDePasse.Location = new Point(50, 140);
            lblMotDePasse.Size = new Size(120, 20);

            txtMotDePasse.Location = new Point(50, 160);
            txtMotDePasse.Size = new Size(280, 25);
            txtMotDePasse.PasswordChar = '*';

            btnConnecter.Text = "Se connecter";
            btnConnecter.Location = new Point(50, 210);
            btnConnecter.Size = new Size(130, 35);
            btnConnecter.BackColor = Color.DarkBlue;
            btnConnecter.ForeColor = Color.White;
            btnConnecter.FlatStyle = FlatStyle.Flat;
            btnConnecter.Click += BtnConnecter_Click;

            btnInscrire.Text = "S'inscrire";
            btnInscrire.Location = new Point(200, 210);
            btnInscrire.Size = new Size(130, 35);
            btnInscrire.BackColor = Color.Gray;
            btnInscrire.ForeColor = Color.White;
            btnInscrire.FlatStyle = FlatStyle.Flat;
            btnInscrire.Click += BtnInscrire_Click;

            lblMessage.Location = new Point(50, 260);
            lblMessage.Size = new Size(280, 20);
            lblMessage.Text = "";

            this.Controls.Add(lblTitre);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblMotDePasse);
            this.Controls.Add(txtMotDePasse);
            this.Controls.Add(btnConnecter);
            this.Controls.Add(btnInscrire);
            this.Controls.Add(lblMessage);
        }

        private void BtnConnecter_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string mdp = txtMotDePasse.Text.Trim();

            if (email == "" || mdp == "")
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            Utilisateur? user = Utilisateur.SeConnecter(email, mdp);

            if (user != null)
            {
                FormAccueil formAccueil = new FormAccueil(user);
                formAccueil.Show();
                this.Hide();
            }
            else
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Email ou mot de passe incorrect.";
            }
        }

        private void BtnInscrire_Click(object? sender, EventArgs e)
        {
            FormInscription formInscription = new FormInscription();
            formInscription.Show();
            this.Hide();
        }
    }
}