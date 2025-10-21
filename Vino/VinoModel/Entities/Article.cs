namespace VinoModel.Entities
{
    public class Article
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public decimal PrixUnitaireClient { get; set; }
        public decimal PrixGroupeClient { get; set; }
        public decimal PrixUnitaireFournisseur { get; set; }
        public int Annee { get; set; }
        public string Maison { get; set; } = string.Empty;
        public decimal Volume { get; set; }
        public decimal DegreAlcool { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set;}

        public List<CommandeFournisseur>? CommandesFournisseur { get; set; }
        public List<CommandeClient>? CommandesClient { get; set; }

        public int StockArticleId { get; set; }
        public StockArticle? StockArticle { get; set; }
    }
}
