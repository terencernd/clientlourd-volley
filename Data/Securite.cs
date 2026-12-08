using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace FCMoureu.Data
{
    /// <summary>
    /// Hachage des mots de passe (PBKDF2 + sel aléatoire) et contrôles de saisie.
    /// Le mot de passe n'est jamais stocké en clair : on enregistre "sel:hash" en Base64.
    /// </summary>
    public static class Securite
    {
        private const int TailleSel = 16;
        private const int TailleHash = 32;
        private const int Iterations = 100000;

        public static string HacherMotDePasse(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(TailleSel);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleHash);
            return Convert.ToBase64String(sel) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifierMotDePasse(string motDePasse, string valeurStockee)
        {
            string[] parties = valeurStockee.Split(':');
            if (parties.Length != 2)
            {
                return false;
            }

            byte[] sel;
            byte[] hashAttendu;
            try
            {
                sel = Convert.FromBase64String(parties[0]);
                hashAttendu = Convert.FromBase64String(parties[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, hashAttendu.Length);

            // Comparaison en temps constant
            return CryptographicOperations.FixedTimeEquals(hash, hashAttendu);
        }

        public static bool EmailValide(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>Au moins 8 caractères, une lettre et un chiffre.</summary>
        public static bool MotDePasseValide(string motDePasse)
        {
            return motDePasse.Length >= 8
                && Regex.IsMatch(motDePasse, "[A-Za-z]")
                && Regex.IsMatch(motDePasse, "[0-9]");
        }
    }
}
