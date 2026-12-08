#nullable disable
namespace FCMoureu
{
    partial class FormEquipe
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
            this.gridJoueurs = new System.Windows.Forms.DataGridView();
            this.lblBiographie = new System.Windows.Forms.Label();
            this.txtBiographie = new System.Windows.Forms.TextBox();
            this.pnlAdmin = new System.Windows.Forms.Panel();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.nudNumero = new System.Windows.Forms.NumericUpDown();
            this.lblPoste = new System.Windows.Forms.Label();
            this.cboPoste = new System.Windows.Forms.ComboBox();
            this.lblNouvelleBio = new System.Windows.Forms.Label();
            this.txtNouvelleBio = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.pnlAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridJoueurs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumero)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "L'équipe";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // gridJoueurs
            // 
            this.gridJoueurs.AllowUserToAddRows = false;
            this.gridJoueurs.AllowUserToDeleteRows = false;
            this.gridJoueurs.AllowUserToResizeRows = false;
            this.gridJoueurs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridJoueurs.BackgroundColor = System.Drawing.Color.White;
            this.gridJoueurs.MultiSelect = false;
            this.gridJoueurs.ReadOnly = true;
            this.gridJoueurs.RowHeadersVisible = false;
            this.gridJoueurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridJoueurs.Location = new System.Drawing.Point(20, 60);
            this.gridJoueurs.Name = "gridJoueurs";
            this.gridJoueurs.Size = new System.Drawing.Size(480, 300);
            this.gridJoueurs.TabIndex = 1;
            this.gridJoueurs.SelectionChanged += new System.EventHandler(this.GridJoueurs_SelectionChanged);
            // 
            // lblBiographie
            // 
            this.lblBiographie.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblBiographie.Text = "Biographie";
            this.lblBiographie.Location = new System.Drawing.Point(520, 62);
            this.lblBiographie.Name = "lblBiographie";
            this.lblBiographie.Size = new System.Drawing.Size(330, 20);
            this.lblBiographie.TabIndex = 2;
            // 
            // txtBiographie
            // 
            this.txtBiographie.Multiline = true;
            this.txtBiographie.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBiographie.BackColor = System.Drawing.Color.White;
            this.txtBiographie.ReadOnly = true;
            this.txtBiographie.Location = new System.Drawing.Point(520, 85);
            this.txtBiographie.Name = "txtBiographie";
            this.txtBiographie.Size = new System.Drawing.Size(330, 275);
            this.txtBiographie.TabIndex = 3;
            // 
            // pnlAdmin
            // 
            this.pnlAdmin.Controls.Add(this.lblNom);
            this.pnlAdmin.Controls.Add(this.txtNom);
            this.pnlAdmin.Controls.Add(this.lblPrenom);
            this.pnlAdmin.Controls.Add(this.txtPrenom);
            this.pnlAdmin.Controls.Add(this.lblNumero);
            this.pnlAdmin.Controls.Add(this.nudNumero);
            this.pnlAdmin.Controls.Add(this.lblPoste);
            this.pnlAdmin.Controls.Add(this.cboPoste);
            this.pnlAdmin.Controls.Add(this.lblNouvelleBio);
            this.pnlAdmin.Controls.Add(this.txtNouvelleBio);
            this.pnlAdmin.Controls.Add(this.btnAjouter);
            this.pnlAdmin.Controls.Add(this.btnSupprimer);
            this.pnlAdmin.Location = new System.Drawing.Point(0, 375);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Size = new System.Drawing.Size(874, 120);
            this.pnlAdmin.TabIndex = 4;
            // 
            // lblNom
            // 
            this.lblNom.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNom.Text = "Nom";
            this.lblNom.Location = new System.Drawing.Point(20, 10);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(150, 20);
            this.lblNom.TabIndex = 5;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(20, 30);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(150, 25);
            this.txtNom.TabIndex = 6;
            // 
            // lblPrenom
            // 
            this.lblPrenom.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblPrenom.Text = "Prénom";
            this.lblPrenom.Location = new System.Drawing.Point(180, 10);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(150, 20);
            this.lblPrenom.TabIndex = 7;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(180, 30);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(150, 25);
            this.txtPrenom.TabIndex = 8;
            // 
            // lblNumero
            // 
            this.lblNumero.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNumero.Text = "N°";
            this.lblNumero.Location = new System.Drawing.Point(340, 10);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(60, 20);
            this.lblNumero.TabIndex = 9;
            // 
            // nudNumero
            // 
            this.nudNumero.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.nudNumero.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNumero.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNumero.Location = new System.Drawing.Point(340, 30);
            this.nudNumero.Name = "nudNumero";
            this.nudNumero.Size = new System.Drawing.Size(60, 23);
            this.nudNumero.TabIndex = 10;
            // 
            // lblPoste
            // 
            this.lblPoste.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblPoste.Text = "Poste";
            this.lblPoste.Location = new System.Drawing.Point(410, 10);
            this.lblPoste.Name = "lblPoste";
            this.lblPoste.Size = new System.Drawing.Size(180, 20);
            this.lblPoste.TabIndex = 11;
            // 
            // cboPoste
            // 
            this.cboPoste.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPoste.Items.AddRange(new object[] { "Passeur", "Attaquant", "Réceptionneur-attaquant", "Central", "Pointu", "Libéro" });
            this.cboPoste.Location = new System.Drawing.Point(410, 30);
            this.cboPoste.Name = "cboPoste";
            this.cboPoste.Size = new System.Drawing.Size(180, 23);
            this.cboPoste.TabIndex = 12;
            // 
            // lblNouvelleBio
            // 
            this.lblNouvelleBio.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNouvelleBio.Text = "Biographie";
            this.lblNouvelleBio.Location = new System.Drawing.Point(600, 10);
            this.lblNouvelleBio.Name = "lblNouvelleBio";
            this.lblNouvelleBio.Size = new System.Drawing.Size(250, 20);
            this.lblNouvelleBio.TabIndex = 13;
            // 
            // txtNouvelleBio
            // 
            this.txtNouvelleBio.Location = new System.Drawing.Point(600, 30);
            this.txtNouvelleBio.Name = "txtNouvelleBio";
            this.txtNouvelleBio.Size = new System.Drawing.Size(250, 25);
            this.txtNouvelleBio.TabIndex = 14;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Text = "Ajouter le joueur";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Location = new System.Drawing.Point(20, 70);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(180, 35);
            this.btnAjouter.TabIndex = 15;
            this.btnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Firebrick;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Text = "Supprimer le joueur sélectionné";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Location = new System.Drawing.Point(210, 70);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(240, 35);
            this.btnSupprimer.TabIndex = 16;
            this.btnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // FormEquipe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(874, 501);
            this.Controls.Add(this.pnlAdmin);
            this.Controls.Add(this.txtBiographie);
            this.Controls.Add(this.lblBiographie);
            this.Controls.Add(this.gridJoueurs);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormEquipe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - L'équipe";
            this.Load += new System.EventHandler(this.FormEquipe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridJoueurs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumero)).EndInit();
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.DataGridView gridJoueurs;
        private System.Windows.Forms.Label lblBiographie;
        private System.Windows.Forms.TextBox txtBiographie;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.NumericUpDown nudNumero;
        private System.Windows.Forms.Label lblPoste;
        private System.Windows.Forms.ComboBox cboPoste;
        private System.Windows.Forms.Label lblNouvelleBio;
        private System.Windows.Forms.TextBox txtNouvelleBio;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnSupprimer;
    }
}
