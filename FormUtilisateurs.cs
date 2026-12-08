using System;
using System.Windows.Forms;
using FCMoureu.Models;

namespace FCMoureu
{
    /// <summary>Administration : liste des comptes et changement de rôle (client / admin).</summary>
    public partial class FormUtilisateurs : Form
    {
        private readonly Utilisateur _admin;

        public FormUtilisateurs(Utilisateur admin)
        {
            InitializeComponent();
            _admin = admin;
        }

        private void FormUtilisateurs_Load(object? sender, EventArgs e)
        {
            ChargerUtilisateurs();
        }

        private void ChargerUtilisateurs()
        {
            try
            {
                gridUtilisateurs.DataSource = Utilisateur.GetAll();
                Ui.Colonnes(gridUtilisateurs, ("Id", "N°"), ("Nom", "Nom"), ("Email", "Email"), ("Role", "Rôle"));
                gridUtilisateurs.Columns["Id"].FillWeight = 25;
            }
            catch (Exception ex)
            {
                Ui.Erreur("Impossible de charger les utilisateurs : " + ex.Message);
            }
        }

        private void GridUtilisateurs_SelectionChanged(object? sender, EventArgs e)
        {
            if (gridUtilisateurs.CurrentRow?.DataBoundItem is Utilisateur u)
            {
                cboRole.SelectedItem = u.Role;
            }
        }

        private void BtnRole_Click(object? sender, EventArgs e)
        {
            if (gridUtilisateurs.CurrentRow?.DataBoundItem is not Utilisateur u)
            {
                Ui.Erreur("Sélectionnez un utilisateur.");
                return;
            }
            if (cboRole.SelectedItem is not string role)
            {
                Ui.Erreur("Choisissez un rôle.");
                return;
            }
            if (u.Id == _admin.Id)
            {
                // Évite que l'administrateur se retire lui-même ses droits
                Ui.Erreur("Vous ne pouvez pas modifier votre propre rôle.");
                return;
            }

            try
            {
                Utilisateur.ModifierRole(u.Id, role);
                ChargerUtilisateurs();
                Ui.Info("Rôle de " + u.Nom + " : " + role + ".");
            }
            catch (Exception ex)
            {
                Ui.Erreur("Modification impossible : " + ex.Message);
            }
        }
    }
}
