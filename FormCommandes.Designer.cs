#nullable disable
namespace FCMoureu
{
    partial class FormCommandes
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
            this.gridCommandes = new System.Windows.Forms.DataGridView();
            this.lblDetail = new System.Windows.Forms.Label();
            this.gridLignes = new System.Windows.Forms.DataGridView();
            this.pnlAdmin = new System.Windows.Forms.Panel();
            this.lblStatut = new System.Windows.Forms.Label();
            this.cboStatut = new System.Windows.Forms.ComboBox();
            this.btnStatut = new System.Windows.Forms.Button();
            this.pnlAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCommandes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLignes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Toutes les commandes";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // gridCommandes
            // 
            this.gridCommandes.AllowUserToAddRows = false;
            this.gridCommandes.AllowUserToDeleteRows = false;
            this.gridCommandes.AllowUserToResizeRows = false;
            this.gridCommandes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCommandes.BackgroundColor = System.Drawing.Color.White;
            this.gridCommandes.MultiSelect = false;
            this.gridCommandes.ReadOnly = true;
            this.gridCommandes.RowHeadersVisible = false;
            this.gridCommandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCommandes.Location = new System.Drawing.Point(20, 60);
            this.gridCommandes.Name = "gridCommandes";
            this.gridCommandes.Size = new System.Drawing.Size(640, 250);
            this.gridCommandes.TabIndex = 1;
            this.gridCommandes.SelectionChanged += new System.EventHandler(this.GridCommandes_SelectionChanged);
            // 
            // lblDetail
            // 
            this.lblDetail.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetail.Text = "Détail de la commande sélectionnée";
            this.lblDetail.Location = new System.Drawing.Point(20, 325);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(400, 20);
            this.lblDetail.TabIndex = 2;
            // 
            // gridLignes
            // 
            this.gridLignes.AllowUserToAddRows = false;
            this.gridLignes.AllowUserToDeleteRows = false;
            this.gridLignes.AllowUserToResizeRows = false;
            this.gridLignes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridLignes.BackgroundColor = System.Drawing.Color.White;
            this.gridLignes.MultiSelect = false;
            this.gridLignes.ReadOnly = true;
            this.gridLignes.RowHeadersVisible = false;
            this.gridLignes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridLignes.Location = new System.Drawing.Point(20, 350);
            this.gridLignes.Name = "gridLignes";
            this.gridLignes.Size = new System.Drawing.Size(640, 150);
            this.gridLignes.TabIndex = 3;
            // 
            // pnlAdmin
            // 
            this.pnlAdmin.Controls.Add(this.lblStatut);
            this.pnlAdmin.Controls.Add(this.cboStatut);
            this.pnlAdmin.Controls.Add(this.btnStatut);
            this.pnlAdmin.Location = new System.Drawing.Point(670, 55);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Size = new System.Drawing.Size(200, 120);
            this.pnlAdmin.TabIndex = 4;
            // 
            // lblStatut
            // 
            this.lblStatut.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblStatut.Text = "Nouveau statut :";
            this.lblStatut.Location = new System.Drawing.Point(10, 10);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(180, 20);
            this.lblStatut.TabIndex = 5;
            // 
            // cboStatut
            // 
            this.cboStatut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatut.Items.AddRange(new object[] { "En attente", "Payée", "Expédiée", "Livrée", "Annulée" });
            this.cboStatut.Location = new System.Drawing.Point(10, 35);
            this.cboStatut.Name = "cboStatut";
            this.cboStatut.Size = new System.Drawing.Size(180, 23);
            this.cboStatut.TabIndex = 6;
            // 
            // btnStatut
            // 
            this.btnStatut.BackColor = System.Drawing.Color.DarkBlue;
            this.btnStatut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatut.ForeColor = System.Drawing.Color.White;
            this.btnStatut.Text = "Modifier le statut";
            this.btnStatut.UseVisualStyleBackColor = false;
            this.btnStatut.Location = new System.Drawing.Point(10, 70);
            this.btnStatut.Name = "btnStatut";
            this.btnStatut.Size = new System.Drawing.Size(180, 35);
            this.btnStatut.TabIndex = 7;
            this.btnStatut.Click += new System.EventHandler(this.BtnStatut_Click);
            // 
            // FormCommandes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(884, 531);
            this.Controls.Add(this.pnlAdmin);
            this.Controls.Add(this.gridLignes);
            this.Controls.Add(this.lblDetail);
            this.Controls.Add(this.gridCommandes);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormCommandes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Commandes";
            this.Load += new System.EventHandler(this.FormCommandes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridCommandes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLignes)).EndInit();
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.DataGridView gridCommandes;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.DataGridView gridLignes;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.ComboBox cboStatut;
        private System.Windows.Forms.Button btnStatut;
    }
}
