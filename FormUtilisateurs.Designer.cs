#nullable disable
namespace FCMoureu
{
    partial class FormUtilisateurs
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
            this.gridUtilisateurs = new System.Windows.Forms.DataGridView();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnRole = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridUtilisateurs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Comptes utilisateurs";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(400, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // gridUtilisateurs
            // 
            this.gridUtilisateurs.AllowUserToAddRows = false;
            this.gridUtilisateurs.AllowUserToDeleteRows = false;
            this.gridUtilisateurs.AllowUserToResizeRows = false;
            this.gridUtilisateurs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUtilisateurs.BackgroundColor = System.Drawing.Color.White;
            this.gridUtilisateurs.MultiSelect = false;
            this.gridUtilisateurs.ReadOnly = true;
            this.gridUtilisateurs.RowHeadersVisible = false;
            this.gridUtilisateurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUtilisateurs.Location = new System.Drawing.Point(20, 60);
            this.gridUtilisateurs.Name = "gridUtilisateurs";
            this.gridUtilisateurs.Size = new System.Drawing.Size(520, 330);
            this.gridUtilisateurs.TabIndex = 1;
            this.gridUtilisateurs.SelectionChanged += new System.EventHandler(this.GridUtilisateurs_SelectionChanged);
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblRole.Text = "Rôle :";
            this.lblRole.Location = new System.Drawing.Point(560, 62);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(160, 20);
            this.lblRole.TabIndex = 2;
            // 
            // cboRole
            // 
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Items.AddRange(new object[] { "client", "admin" });
            this.cboRole.Location = new System.Drawing.Point(560, 85);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(160, 23);
            this.cboRole.TabIndex = 3;
            // 
            // btnRole
            // 
            this.btnRole.BackColor = System.Drawing.Color.DarkBlue;
            this.btnRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRole.ForeColor = System.Drawing.Color.White;
            this.btnRole.Text = "Modifier le rôle";
            this.btnRole.UseVisualStyleBackColor = false;
            this.btnRole.Location = new System.Drawing.Point(560, 120);
            this.btnRole.Name = "btnRole";
            this.btnRole.Size = new System.Drawing.Size(160, 35);
            this.btnRole.TabIndex = 4;
            this.btnRole.Click += new System.EventHandler(this.BtnRole_Click);
            // 
            // FormUtilisateurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(744, 421);
            this.Controls.Add(this.btnRole);
            this.Controls.Add(this.cboRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.gridUtilisateurs);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormUtilisateurs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Utilisateurs";
            this.Load += new System.EventHandler(this.FormUtilisateurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridUtilisateurs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.DataGridView gridUtilisateurs;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnRole;
    }
}
