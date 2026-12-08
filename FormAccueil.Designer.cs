#nullable disable
namespace FCMoureu
{
    partial class FormAccueil
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBienvenue = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.btnBoutique = new System.Windows.Forms.Button();
            this.btnCommandes = new System.Windows.Forms.Button();
            this.btnEquipe = new System.Windows.Forms.Button();
            this.btnActualites = new System.Windows.Forms.Button();
            this.pnlAdmin = new System.Windows.Forms.Panel();
            this.btnProduits = new System.Windows.Forms.Button();
            this.btnUtilisateurs = new System.Windows.Forms.Button();
            this.lblAlerteStock = new System.Windows.Forms.Label();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.pnlAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBienvenue
            // 
            this.lblBienvenue.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.lblBienvenue.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBienvenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBienvenue.Text = "Bienvenue !";
            this.lblBienvenue.Location = new System.Drawing.Point(20, 25);
            this.lblBienvenue.Name = "lblBienvenue";
            this.lblBienvenue.Size = new System.Drawing.Size(465, 40);
            this.lblBienvenue.TabIndex = 0;
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Italic);
            this.lblSousTitre.ForeColor = System.Drawing.Color.Gray;
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSousTitre.Text = "Volleyball & Boutique officielle";
            this.lblSousTitre.Location = new System.Drawing.Point(20, 70);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(465, 25);
            this.lblSousTitre.TabIndex = 1;
            // 
            // btnBoutique
            // 
            this.btnBoutique.BackColor = System.Drawing.Color.DarkBlue;
            this.btnBoutique.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoutique.ForeColor = System.Drawing.Color.White;
            this.btnBoutique.Text = "Boutique";
            this.btnBoutique.UseVisualStyleBackColor = false;
            this.btnBoutique.Location = new System.Drawing.Point(147, 115);
            this.btnBoutique.Name = "btnBoutique";
            this.btnBoutique.Size = new System.Drawing.Size(210, 42);
            this.btnBoutique.TabIndex = 2;
            this.btnBoutique.Click += new System.EventHandler(this.BtnBoutique_Click);
            // 
            // btnCommandes
            // 
            this.btnCommandes.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCommandes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCommandes.ForeColor = System.Drawing.Color.White;
            this.btnCommandes.Text = "Mes commandes";
            this.btnCommandes.UseVisualStyleBackColor = false;
            this.btnCommandes.Location = new System.Drawing.Point(147, 170);
            this.btnCommandes.Name = "btnCommandes";
            this.btnCommandes.Size = new System.Drawing.Size(210, 42);
            this.btnCommandes.TabIndex = 3;
            this.btnCommandes.Click += new System.EventHandler(this.BtnCommandes_Click);
            // 
            // btnEquipe
            // 
            this.btnEquipe.BackColor = System.Drawing.Color.DarkGreen;
            this.btnEquipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipe.ForeColor = System.Drawing.Color.White;
            this.btnEquipe.Text = "L'équipe";
            this.btnEquipe.UseVisualStyleBackColor = false;
            this.btnEquipe.Location = new System.Drawing.Point(147, 225);
            this.btnEquipe.Name = "btnEquipe";
            this.btnEquipe.Size = new System.Drawing.Size(210, 42);
            this.btnEquipe.TabIndex = 4;
            this.btnEquipe.Click += new System.EventHandler(this.BtnEquipe_Click);
            // 
            // btnActualites
            // 
            this.btnActualites.BackColor = System.Drawing.Color.DarkOrange;
            this.btnActualites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualites.ForeColor = System.Drawing.Color.White;
            this.btnActualites.Text = "Actualités";
            this.btnActualites.UseVisualStyleBackColor = false;
            this.btnActualites.Location = new System.Drawing.Point(147, 280);
            this.btnActualites.Name = "btnActualites";
            this.btnActualites.Size = new System.Drawing.Size(210, 42);
            this.btnActualites.TabIndex = 5;
            this.btnActualites.Click += new System.EventHandler(this.BtnActualites_Click);
            // 
            // pnlAdmin
            // 
            this.pnlAdmin.Controls.Add(this.btnProduits);
            this.pnlAdmin.Controls.Add(this.btnUtilisateurs);
            this.pnlAdmin.Controls.Add(this.lblAlerteStock);
            this.pnlAdmin.Location = new System.Drawing.Point(0, 335);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Size = new System.Drawing.Size(504, 140);
            this.pnlAdmin.TabIndex = 6;
            // 
            // btnProduits
            // 
            this.btnProduits.BackColor = System.Drawing.Color.Purple;
            this.btnProduits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduits.ForeColor = System.Drawing.Color.White;
            this.btnProduits.Text = "Gestion des produits";
            this.btnProduits.UseVisualStyleBackColor = false;
            this.btnProduits.Location = new System.Drawing.Point(147, 0);
            this.btnProduits.Name = "btnProduits";
            this.btnProduits.Size = new System.Drawing.Size(210, 42);
            this.btnProduits.TabIndex = 7;
            this.btnProduits.Click += new System.EventHandler(this.BtnProduits_Click);
            // 
            // btnUtilisateurs
            // 
            this.btnUtilisateurs.BackColor = System.Drawing.Color.Purple;
            this.btnUtilisateurs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUtilisateurs.ForeColor = System.Drawing.Color.White;
            this.btnUtilisateurs.Text = "Utilisateurs";
            this.btnUtilisateurs.UseVisualStyleBackColor = false;
            this.btnUtilisateurs.Location = new System.Drawing.Point(147, 55);
            this.btnUtilisateurs.Name = "btnUtilisateurs";
            this.btnUtilisateurs.Size = new System.Drawing.Size(210, 42);
            this.btnUtilisateurs.TabIndex = 8;
            this.btnUtilisateurs.Click += new System.EventHandler(this.BtnUtilisateurs_Click);
            // 
            // lblAlerteStock
            // 
            this.lblAlerteStock.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlerteStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAlerteStock.Text = "";
            this.lblAlerteStock.Location = new System.Drawing.Point(20, 108);
            this.lblAlerteStock.Name = "lblAlerteStock";
            this.lblAlerteStock.Size = new System.Drawing.Size(465, 22);
            this.lblAlerteStock.TabIndex = 9;
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.BackColor = System.Drawing.Color.Gray;
            this.btnDeconnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeconnexion.ForeColor = System.Drawing.Color.White;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = false;
            this.btnDeconnexion.Location = new System.Drawing.Point(147, 485);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(210, 35);
            this.btnDeconnexion.TabIndex = 10;
            this.btnDeconnexion.Click += new System.EventHandler(this.BtnDeconnexion_Click);
            // 
            // FormAccueil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(504, 581);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.pnlAdmin);
            this.Controls.Add(this.btnActualites);
            this.Controls.Add(this.btnEquipe);
            this.Controls.Add(this.btnCommandes);
            this.Controls.Add(this.btnBoutique);
            this.Controls.Add(this.lblSousTitre);
            this.Controls.Add(this.lblBienvenue);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAccueil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FC Moureu - Accueil";
            this.Activated += new System.EventHandler(this.FormAccueil_Activated);
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBienvenue;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Button btnBoutique;
        private System.Windows.Forms.Button btnCommandes;
        private System.Windows.Forms.Button btnEquipe;
        private System.Windows.Forms.Button btnActualites;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.Button btnProduits;
        private System.Windows.Forms.Button btnUtilisateurs;
        private System.Windows.Forms.Label lblAlerteStock;
        private System.Windows.Forms.Button btnDeconnexion;
    }
}
