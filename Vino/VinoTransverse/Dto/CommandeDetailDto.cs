namespace VinoTransverse.Dto
{
    public class CommandeDetailDto
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleReference { get; set; } = string.Empty;
        public string ArticleLibelle { get; set; } = string.Empty;
        public string? ArticleImageUrl { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}
