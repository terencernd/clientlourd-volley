#nullable disable
namespace FCMoureu
{
    partial class FormActualites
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
            this.lblTitre = new System.Windows.Forms.Label();
            this.lstActualites = new System.Windows.Forms.ListBox();
            this.txtContenu = new System.Windows.Forms.TextBox();
            this.pnlAdmin = new System.Windows.Forms.Panel();
            this.lblNouveauTitre = new System.Windows.Forms.Label();
            this.txtNouveauTitre = new System.Windows.Forms.TextBox();
            this.lblNouveauContenu = new System.Windows.Forms.Label();
            this.txtNouveauContenu = new System.Windows.Forms.TextBox();
            this.btnPublier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.pnlAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Actualités du club";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // lstActualites
            // 
            this.lstActualites.FormattingEnabled = true;
            this.lstActualites.IntegralHeight = false;
            this.lstActualites.Location = new System.Drawing.Point(20, 60);
            this.lstActualites.Name = "lstActualites";
            this.lstActualites.Size = new System.Drawing.Size(300, 300);
            this.lstActualites.TabIndex = 1;
            this.lstActualites.SelectedIndexChanged += new System.EventHandler(this.LstActualites_SelectedIndexChanged);
            // 
            // txtContenu
            // 
            this.txtContenu.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular);
            this.txtContenu.Multiline = true;
            this.txtContenu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContenu.BackColor = System.Drawing.Color.White;
            this.txtContenu.ReadOnly = true;
            this.txtContenu.Location = new System.Drawing.Point(340, 60);
            this.txtContenu.Name = "txtContenu";
            this.txtContenu.Size = new System.Drawing.Size(470, 300);
            this.txtContenu.TabIndex = 2;
            // 
            // pnlAdmin
            // 
            this.pnlAdmin.Controls.Add(this.lblNouveauTitre);
            this.pnlAdmin.Controls.Add(this.txtNouveauTitre);
            this.pnlAdmin.Controls.Add(this.lblNouveauContenu);
            this.pnlAdmin.Controls.Add(this.txtNouveauContenu);
            this.pnlAdmin.Controls.Add(this.btnPublier);
            this.pnlAdmin.Controls.Add(this.btnSupprimer);
            this.pnlAdmin.Location = new System.Drawing.Point(0, 375);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Size = new System.Drawing.Size(834, 215);
            this.pnlAdmin.TabIndex = 3;
            // 
            // lblNouveauTitre
            // 
            this.lblNouveauTitre.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblNouveauTitre.Text = "Titre de la nouvelle actualité";
            this.lblNouveauTitre.Location = new System.Drawing.Point(20, 10);
            this.lblNouveauTitre.Name = "lblNouveauTitre";
            this.lblNouveauTitre.Size = new System.Drawing.Size(400, 20);
            this.lblNouveauTitre.TabIndex = 4;
            // 
            // txtNouveauTitre
            // 
            this.txtNouveauTitre.Location = new System.Drawing.Point(20, 30);
            this.txtNouveauTitre.Name = "txtNouveauTitre";
            this.txtNouveauTitre.Size = new System.Drawing.Size(790, 25);
            this.txtNouveauTitre.TabIndex = 5;
            // 
            // lblNouveauContenu
            // 
            this.lblNouveauContenu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblNouveauContenu.Text = "Contenu";
            this.lblNouveauContenu.Location = new System.Drawing.Point(20, 60);
            this.lblNouveauContenu.Name = "lblNouveauContenu";
            this.lblNouveauContenu.Size = new System.Drawing.Size(400, 20);
            this.lblNouveauContenu.TabIndex = 6;
            // 
            // txtNouveauContenu
            // 
            this.txtNouveauContenu.Multiline = true;
            this.txtNouveauContenu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNouveauContenu.Location = new System.Drawing.Point(20, 80);
            this.txtNouveauContenu.Name = "txtNouveauContenu";
            this.txtNouveauContenu.Size = new System.Drawing.Size(790, 70);
            this.txtNouveauContenu.TabIndex = 7;
            // 
            // btnPublier
            // 
            this.btnPublier.BackColor = System.Drawing.Color.DarkGreen;
            this.btnPublier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublier.ForeColor = System.Drawing.Color.White;
            this.btnPublier.Text = "Publier";
            this.btnPublier.UseVisualStyleBackColor = false;
            this.btnPublier.Location = new System.Drawing.Point(20, 165);
            this.btnPublier.Name = "btnPublier";
            this.btnPublier.Size = new System.Drawing.Size(150, 35);
            this.btnPublier.TabIndex = 8;
            this.btnPublier.Click += new System.EventHandler(this.BtnPublier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Firebrick;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Text = "Supprimer l'actualité sélectionnée";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Location = new System.Drawing.Point(180, 165);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(260, 35);
            this.btnSupprimer.TabIndex = 9;
            this.btnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // FormActualites
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(834, 601);
            this.Controls.Add(this.pnlAdmin);
            this.Controls.Add(this.txtContenu);
            this.Controls.Add(this.lstActualites);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormActualites";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Actualités";
            this.Load += new System.EventHandler(this.FormActualites_Load);
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.ListBox lstActualites;
        private System.Windows.Forms.TextBox txtContenu;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.Label lblNouveauTitre;
        private System.Windows.Forms.TextBox txtNouveauTitre;
        private System.Windows.Forms.Label lblNouveauContenu;
        private System.Windows.Forms.TextBox txtNouveauContenu;
        private System.Windows.Forms.Button btnPublier;
        private System.Windows.Forms.Button btnSupprimer;
    }
}
