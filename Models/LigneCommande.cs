namespace FCMoureu.Models
{
    /// <summary>Une ligne du panier ou d'une commande (un produit et sa quantité).</summary>
    public class LigneCommande
    {
        public int ProduitId { get; set; }
        public string? NomProduit { get; set; }
        public int Quantite { get; set; }
        public double PrixUnitaire { get; set; }

        public double SousTotal
        {
            get { return Quantite * PrixUnitaire; }
        }
    }
}
