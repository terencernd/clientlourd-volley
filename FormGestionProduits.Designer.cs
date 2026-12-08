#nullable disable
namespace FCMoureu
{
    partial class FormGestionProduits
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
            this.gridProduits = new System.Windows.Forms.DataGridView();
            this.lblAlerte = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.nudPrix = new System.Windows.Forms.NumericUpDown();
            this.lblSeuil = new System.Windows.Forms.Label();
            this.nudSeuil = new System.Windows.Forms.NumericUpDown();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cboCategorie = new System.Windows.Forms.ComboBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridProduits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeuil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Gestion des produits";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // gridProduits
            // 
            this.gridProduits.AllowUserToAddRows = false;
            this.gridProduits.AllowUserToDeleteRows = false;
            this.gridProduits.AllowUserToResizeRows = false;
            this.gridProduits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridProduits.BackgroundColor = System.Drawing.Color.White;
            this.gridProduits.MultiSelect = false;
            this.gridProduits.ReadOnly = true;
            this.gridProduits.RowHeadersVisible = false;
            this.gridProduits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridProduits.Location = new System.Drawing.Point(20, 60);
            this.gridProduits.Name = "gridProduits";
            this.gridProduits.Size = new System.Drawing.Size(560, 430);
            this.gridProduits.TabIndex = 1;
            this.gridProduits.SelectionChanged += new System.EventHandler(this.GridProduits_SelectionChanged);
            this.gridProduits.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.GridProduits_DataBindingComplete);
            // 
            // lblAlerte
            // 
            this.lblAlerte.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlerte.Text = "";
            this.lblAlerte.Location = new System.Drawing.Point(20, 500);
            this.lblAlerte.Name = "lblAlerte";
            this.lblAlerte.Size = new System.Drawing.Size(560, 22);
            this.lblAlerte.TabIndex = 2;
            // 
            // lblNom
            // 
            this.lblNom.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNom.Text = "Nom :";
            this.lblNom.Location = new System.Drawing.Point(600, 65);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(270, 20);
            this.lblNom.TabIndex = 3;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(600, 85);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(270, 25);
            this.txtNom.TabIndex = 4;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblDescription.Text = "Description :";
            this.lblDescription.Location = new System.Drawing.Point(600, 115);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(270, 20);
            this.lblDescription.TabIndex = 5;
            // 
            // txtDescription
            // 
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Location = new System.Drawing.Point(600, 135);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(270, 60);
            this.txtDescription.TabIndex = 6;
            // 
            // lblPrix
            // 
            this.lblPrix.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblPrix.Text = "Prix (€) :";
            this.lblPrix.Location = new System.Drawing.Point(600, 200);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(120, 20);
            this.lblPrix.TabIndex = 7;
            // 
            // nudPrix
            // 
            this.nudPrix.DecimalPlaces = 2;
            this.nudPrix.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPrix.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudPrix.Location = new System.Drawing.Point(600, 220);
            this.nudPrix.Name = "nudPrix";
            this.nudPrix.Size = new System.Drawing.Size(120, 23);
            this.nudPrix.TabIndex = 8;
            // 
            // lblSeuil
            // 
            this.lblSeuil.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblSeuil.Text = "Seuil d'alerte :";
            this.lblSeuil.Location = new System.Drawing.Point(750, 200);
            this.lblSeuil.Name = "lblSeuil";
            this.lblSeuil.Size = new System.Drawing.Size(120, 20);
            this.lblSeuil.TabIndex = 9;
            // 
            // nudSeuil
            // 
            this.nudSeuil.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudSeuil.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudSeuil.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudSeuil.Location = new System.Drawing.Point(750, 220);
            this.nudSeuil.Name = "nudSeuil";
            this.nudSeuil.Size = new System.Drawing.Size(120, 23);
            this.nudSeuil.TabIndex = 10;
            // 
            // lblCategorie
            // 
            this.lblCategorie.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblCategorie.Text = "Catégorie :";
            this.lblCategorie.Location = new System.Drawing.Point(600, 250);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(270, 20);
            this.lblCategorie.TabIndex = 11;
            // 
            // cboCategorie
            // 
            this.cboCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategorie.Location = new System.Drawing.Point(600, 270);
            this.cboCategorie.Name = "cboCategorie";
            this.cboCategorie.Size = new System.Drawing.Size(270, 23);
            this.cboCategorie.TabIndex = 12;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblStock.Text = "Stock :";
            this.lblStock.Location = new System.Drawing.Point(600, 300);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(120, 20);
            this.lblStock.TabIndex = 13;
            // 
            // nudStock
            // 
            this.nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStock.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudStock.Location = new System.Drawing.Point(600, 320);
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(120, 23);
            this.nudStock.TabIndex = 14;
            // 
            // btnStock
            // 
            this.btnStock.BackColor = System.Drawing.Color.DarkOrange;
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.ForeColor = System.Drawing.Color.White;
            this.btnStock.Text = "Mettre à jour le stock";
            this.btnStock.UseVisualStyleBackColor = false;
            this.btnStock.Location = new System.Drawing.Point(730, 317);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(140, 30);
            this.btnStock.TabIndex = 15;
            this.btnStock.Click += new System.EventHandler(this.BtnStock_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.Color.Gray;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.ForeColor = System.Drawing.Color.White;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Location = new System.Drawing.Point(600, 380);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(130, 35);
            this.btnNouveau.TabIndex = 16;
            this.btnNouveau.Click += new System.EventHandler(this.BtnNouveau_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Location = new System.Drawing.Point(740, 380);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(130, 35);
            this.btnAjouter.TabIndex = 17;
            this.btnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.DarkBlue;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Location = new System.Drawing.Point(600, 425);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(130, 35);
            this.btnModifier.TabIndex = 18;
            this.btnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Firebrick;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Location = new System.Drawing.Point(740, 425);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(130, 35);
            this.btnSupprimer.TabIndex = 19;
            this.btnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // FormGestionProduits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(894, 541);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnNouveau);
            this.Controls.Add(this.btnStock);
            this.Controls.Add(this.nudStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.cboCategorie);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.nudSeuil);
            this.Controls.Add(this.lblSeuil);
            this.Controls.Add(this.nudPrix);
            this.Controls.Add(this.lblPrix);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblAlerte);
            this.Controls.Add(this.gridProduits);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormGestionProduits";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Gestion des produits";
            this.Load += new System.EventHandler(this.FormGestionProduits_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridProduits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeuil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.DataGridView gridProduits;
        private System.Windows.Forms.Label lblAlerte;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.NumericUpDown nudPrix;
        private System.Windows.Forms.Label lblSeuil;
        private System.Windows.Forms.NumericUpDown nudSeuil;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox cboCategorie;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
    }
}
