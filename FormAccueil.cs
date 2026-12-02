using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    public class FormAccueil : Form
    {
        private Utilisateur _user;

        private Label lblBienvenue = new Label();
        private Label lblSousTitre = new Label();
        private Button btnBoutique = new Button();
        private Button btnEquipe = new Button();
        private Button btnActualites = new Button();
        private Button btnDeconnexion = new Button();

        public FormAccueil(Utilisateur user)
        {
            _user = user;
            InitialiserInterface();
        }

        private void InitialiserInterface()
        {
            this.Text = "FC Moureu - Accueil";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblBienvenue.Text = "Bienvenue " + _user.Nom + " !";
            lblBienvenue.Font = new Font("Arial", 18, FontStyle.Bold);
            lblBienvenue.ForeColor = Color.DarkBlue;
            lblBienvenue.Location = new Point(80, 30);
            lblBienvenue.Size = new Size(350, 40);

            lblSousTitre.Text = "Volleyball & Boutique officielle";
            lblSousTitre.Font = new Font("Arial", 11, FontStyle.Italic);
            lblSousTitre.ForeColor = Color.Gray;
            lblSousTitre.Location = new Point(120, 75);
            lblSousTitre.Size = new Size(280, 25);

            btnBoutique.Text = "Boutique";
            btnBoutique.Location = new Point(150, 130);
            btnBoutique.Size = new Size(200, 45);
            btnBoutique.BackColor = Color.DarkBlue;
            btnBoutique.ForeColor = Color.White;
            btnBoutique.FlatStyle = FlatStyle.Flat;
            btnBoutique.Click += BtnBoutique_Click;

            btnEquipe.Text = "L'équipe";
            btnEquipe.Location = new Point(150, 190);
            btnEquipe.Size = new Size(200, 45);
            btnEquipe.BackColor = Color.DarkGreen;
            btnEquipe.ForeColor = Color.White;
            btnEquipe.FlatStyle = FlatStyle.Flat;
            btnEquipe.Click += BtnEquipe_Click;

            btnActualites.Text = "Actualités";
            btnActualites.Location = new Point(150, 250);
            btnActualites.Size = new Size(200, 45);
            btnActualites.BackColor = Color.DarkOrange;
            btnActualites.ForeColor = Color.White;
            btnActualites.FlatStyle = FlatStyle.Flat;
            btnActualites.Click += BtnActualites_Click;

            btnDeconnexion.Text = "Se déconnecter";
            btnDeconnexion.Location = new Point(150, 330);
            btnDeconnexion.Size = new Size(200, 35);
            btnDeconnexion.BackColor = Color.Gray;
            btnDeconnexion.ForeColor = Color.White;
            btnDeconnexion.FlatStyle = FlatStyle.Flat;
            btnDeconnexion.Click += BtnDeconnexion_Click;

            this.Controls.Add(lblBienvenue);
            this.Controls.Add(lblSousTitre);
            this.Controls.Add(btnBoutique);
            this.Controls.Add(btnEquipe);
            this.Controls.Add(btnActualites);
            this.Controls.Add(btnDeconnexion);
        }

        private void BtnBoutique_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Page boutique à venir !");
        }

        private void BtnEquipe_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Page équipe à venir !");
        }

        private void BtnActualites_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Page actualités à venir !");
        }

        private void BtnDeconnexion_Click(object? sender, EventArgs e)
        {
            FormConnection formConnection = new FormConnection();
            formConnection.Show();
            this.Close();
        }
    }
}