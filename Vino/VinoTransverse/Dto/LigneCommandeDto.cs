namespace VinoTransverse.Dto
{
    public class LigneCommandeDto
    {
        public int ArticleId { get; set; }
        public string ArticleReference { get; set; } = string.Empty;
        public string ArticleLibelle { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}
