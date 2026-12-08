#nullable disable
namespace FCMoureu
{
    partial class FormInscription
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
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblMdp = new System.Windows.Forms.Label();
            this.txtMdp = new System.Windows.Forms.TextBox();
            this.lblMdp2 = new System.Windows.Forms.Label();
            this.txtMdp2 = new System.Windows.Forms.TextBox();
            this.btnInscrire = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitre.Text = "Créer un compte";
            this.lblTitre.Location = new System.Drawing.Point(60, 20);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(260, 35);
            this.lblTitre.TabIndex = 0;
            // 
            // lblNom
            // 
            this.lblNom.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNom.Text = "Nom :";
            this.lblNom.Location = new System.Drawing.Point(50, 70);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(120, 20);
            this.lblNom.TabIndex = 1;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(50, 90);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(280, 25);
            this.txtNom.TabIndex = 2;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblEmail.Text = "Email :";
            this.lblEmail.Location = new System.Drawing.Point(50, 125);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(120, 20);
            this.lblEmail.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(50, 145);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 25);
            this.txtEmail.TabIndex = 4;
            // 
            // lblMdp
            // 
            this.lblMdp.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblMdp.Text = "Mot de passe :";
            this.lblMdp.Location = new System.Drawing.Point(50, 180);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(120, 20);
            this.lblMdp.TabIndex = 5;
            // 
            // txtMdp
            // 
            this.txtMdp.PasswordChar = '*';
            this.txtMdp.Location = new System.Drawing.Point(50, 200);
            this.txtMdp.Name = "txtMdp";
            this.txtMdp.Size = new System.Drawing.Size(280, 25);
            this.txtMdp.TabIndex = 6;
            // 
            // lblMdp2
            // 
            this.lblMdp2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblMdp2.Text = "Confirmer mot de passe :";
            this.lblMdp2.Location = new System.Drawing.Point(50, 235);
            this.lblMdp2.Name = "lblMdp2";
            this.lblMdp2.Size = new System.Drawing.Size(200, 20);
            this.lblMdp2.TabIndex = 7;
            // 
            // txtMdp2
            // 
            this.txtMdp2.PasswordChar = '*';
            this.txtMdp2.Location = new System.Drawing.Point(50, 255);
            this.txtMdp2.Name = "txtMdp2";
            this.txtMdp2.Size = new System.Drawing.Size(280, 25);
            this.txtMdp2.TabIndex = 8;
            // 
            // btnInscrire
            // 
            this.btnInscrire.BackColor = System.Drawing.Color.DarkBlue;
            this.btnInscrire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscrire.ForeColor = System.Drawing.Color.White;
            this.btnInscrire.Text = "S'inscrire";
            this.btnInscrire.UseVisualStyleBackColor = false;
            this.btnInscrire.Location = new System.Drawing.Point(50, 305);
            this.btnInscrire.Name = "btnInscrire";
            this.btnInscrire.Size = new System.Drawing.Size(130, 35);
            this.btnInscrire.TabIndex = 9;
            this.btnInscrire.Click += new System.EventHandler(this.BtnInscrire_Click);
            // 
            // btnRetour
            // 
            this.btnRetour.BackColor = System.Drawing.Color.Gray;
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.ForeColor = System.Drawing.Color.White;
            this.btnRetour.Text = "Retour";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Location = new System.Drawing.Point(200, 305);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(130, 35);
            this.btnRetour.TabIndex = 10;
            this.btnRetour.Click += new System.EventHandler(this.BtnRetour_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblMessage.Text = "";
            this.lblMessage.Location = new System.Drawing.Point(50, 355);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(300, 35);
            this.lblMessage.TabIndex = 11;
            // 
            // FormInscription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnInscrire;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(384, 411);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnRetour);
            this.Controls.Add(this.btnInscrire);
            this.Controls.Add(this.txtMdp2);
            this.Controls.Add(this.lblMdp2);
            this.Controls.Add(this.txtMdp);
            this.Controls.Add(this.lblMdp);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormInscription";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Inscription";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblMdp;
        private System.Windows.Forms.TextBox txtMdp;
        private System.Windows.Forms.Label lblMdp2;
        private System.Windows.Forms.TextBox txtMdp2;
        private System.Windows.Forms.Button btnInscrire;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblMessage;
    }
}
