using System.Drawing;
using System.Windows.Forms;

namespace FCMoureu
{
    /// <summary>Méthodes communes : messages, mise en forme des tableaux, couleurs.</summary>
    public static class Ui
    {
        public static readonly Color Vert = Color.DarkGreen;
        public static readonly Color Orange = Color.DarkOrange;
        public static readonly Color Rouge = Color.Firebrick;

        /// <summary>Change les en-têtes et cache les colonnes qui ne sont pas listées.</summary>
        public static void Colonnes(DataGridView grille, params (string nom, string entete)[] colonnes)
        {
            foreach (DataGridViewColumn colonne in grille.Columns)
            {
                colonne.Visible = false;
            }
            foreach (var (nom, entete) in colonnes)
            {
                if (grille.Columns.Contains(nom))
                {
                    grille.Columns[nom].Visible = true;
                    grille.Columns[nom].HeaderText = entete;
                }
            }
        }

        public static void FormatPrix(DataGridView grille, params string[] colonnes)
        {
            foreach (string nom in colonnes)
            {
                if (grille.Columns.Contains(nom))
                {
                    grille.Columns[nom].DefaultCellStyle.Format = "0.00 €";
                }
            }
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Erreur(string message)
        {
            MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmer(string message)
        {
            return MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
