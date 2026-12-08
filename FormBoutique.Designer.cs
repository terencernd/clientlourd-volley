#nullable disable
namespace FCMoureu
{
    partial class FormBoutique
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
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cboCategorie = new System.Windows.Forms.ComboBox();
            this.gridProduits = new System.Windows.Forms.DataGridView();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.nudQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.lblPanier = new System.Windows.Forms.Label();
            this.gridPanier = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnRetirer = new System.Windows.Forms.Button();
            this.btnVider = new System.Windows.Forms.Button();
            this.btnCommander = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridProduits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPanier)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Boutique officielle";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // lblCategorie
            // 
            this.lblCategorie.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblCategorie.Text = "Catégorie :";
            this.lblCategorie.Location = new System.Drawing.Point(20, 63);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(85, 20);
            this.lblCategorie.TabIndex = 1;
            // 
            // cboCategorie
            // 
            this.cboCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategorie.Location = new System.Drawing.Point(110, 60);
            this.cboCategorie.Name = "cboCategorie";
            this.cboCategorie.Size = new System.Drawing.Size(200, 23);
            this.cboCategorie.TabIndex = 2;
            this.cboCategorie.SelectedIndexChanged += new System.EventHandler(this.CboCategorie_SelectedIndexChanged);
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
            this.gridProduits.Location = new System.Drawing.Point(20, 95);
            this.gridProduits.Name = "gridProduits";
            this.gridProduits.Size = new System.Drawing.Size(560, 360);
            this.gridProduits.TabIndex = 3;
            this.gridProduits.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.GridProduits_DataBindingComplete);
            // 
            // lblQuantite
            // 
            this.lblQuantite.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblQuantite.Text = "Quantité :";
            this.lblQuantite.Location = new System.Drawing.Point(20, 473);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(85, 20);
            this.lblQuantite.TabIndex = 4;
            // 
            // nudQuantite
            // 
            this.nudQuantite.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.nudQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantite.Location = new System.Drawing.Point(110, 470);
            this.nudQuantite.Name = "nudQuantite";
            this.nudQuantite.Size = new System.Drawing.Size(70, 23);
            this.nudQuantite.TabIndex = 5;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.DarkBlue;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Text = "Ajouter au panier";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Location = new System.Drawing.Point(200, 466);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(160, 32);
            this.btnAjouter.TabIndex = 6;
            this.btnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // lblPanier
            // 
            this.lblPanier.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblPanier.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPanier.Text = "Mon panier";
            this.lblPanier.Location = new System.Drawing.Point(600, 55);
            this.lblPanier.Name = "lblPanier";
            this.lblPanier.Size = new System.Drawing.Size(300, 30);
            this.lblPanier.TabIndex = 7;
            // 
            // gridPanier
            // 
            this.gridPanier.AllowUserToAddRows = false;
            this.gridPanier.AllowUserToDeleteRows = false;
            this.gridPanier.AllowUserToResizeRows = false;
            this.gridPanier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPanier.BackgroundColor = System.Drawing.Color.White;
            this.gridPanier.MultiSelect = false;
            this.gridPanier.ReadOnly = true;
            this.gridPanier.RowHeadersVisible = false;
            this.gridPanier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPanier.Location = new System.Drawing.Point(600, 95);
            this.gridPanier.Name = "gridPanier";
            this.gridPanier.Size = new System.Drawing.Size(300, 300);
            this.gridPanier.TabIndex = 8;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Text = "Total : 0,00 €";
            this.lblTotal.Location = new System.Drawing.Point(600, 405);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(300, 25);
            this.lblTotal.TabIndex = 9;
            // 
            // btnRetirer
            // 
            this.btnRetirer.BackColor = System.Drawing.Color.Gray;
            this.btnRetirer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetirer.ForeColor = System.Drawing.Color.White;
            this.btnRetirer.Text = "Retirer";
            this.btnRetirer.UseVisualStyleBackColor = false;
            this.btnRetirer.Location = new System.Drawing.Point(600, 440);
            this.btnRetirer.Name = "btnRetirer";
            this.btnRetirer.Size = new System.Drawing.Size(145, 32);
            this.btnRetirer.TabIndex = 10;
            this.btnRetirer.Click += new System.EventHandler(this.BtnRetirer_Click);
            // 
            // btnVider
            // 
            this.btnVider.BackColor = System.Drawing.Color.Gray;
            this.btnVider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVider.ForeColor = System.Drawing.Color.White;
            this.btnVider.Text = "Vider";
            this.btnVider.UseVisualStyleBackColor = false;
            this.btnVider.Location = new System.Drawing.Point(755, 440);
            this.btnVider.Name = "btnVider";
            this.btnVider.Size = new System.Drawing.Size(145, 32);
            this.btnVider.TabIndex = 11;
            this.btnVider.Click += new System.EventHandler(this.BtnVider_Click);
            // 
            // btnCommander
            // 
            this.btnCommander.BackColor = System.Drawing.Color.DarkGreen;
            this.btnCommander.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCommander.ForeColor = System.Drawing.Color.White;
            this.btnCommander.Text = "Commander";
            this.btnCommander.UseVisualStyleBackColor = false;
            this.btnCommander.Location = new System.Drawing.Point(600, 480);
            this.btnCommander.Name = "btnCommander";
            this.btnCommander.Size = new System.Drawing.Size(300, 40);
            this.btnCommander.TabIndex = 12;
            this.btnCommander.Click += new System.EventHandler(this.BtnCommander_Click);
            // 
            // FormBoutique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(924, 541);
            this.Controls.Add(this.btnCommander);
            this.Controls.Add(this.btnVider);
            this.Controls.Add(this.btnRetirer);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.gridPanier);
            this.Controls.Add(this.lblPanier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.nudQuantite);
            this.Controls.Add(this.lblQuantite);
            this.Controls.Add(this.gridProduits);
            this.Controls.Add(this.cboCategorie);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormBoutique";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Boutique";
            this.Load += new System.EventHandler(this.FormBoutique_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridProduits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPanier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox cboCategorie;
        private System.Windows.Forms.DataGridView gridProduits;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.NumericUpDown nudQuantite;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Label lblPanier;
        private System.Windows.Forms.DataGridView gridPanier;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRetirer;
        private System.Windows.Forms.Button btnVider;
        private System.Windows.Forms.Button btnCommander;
    }
}
