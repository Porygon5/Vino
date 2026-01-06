namespace VinoTransverse.Dto
{
    public class CommandeFournisseurDto
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime DateCommande { get; set; }
        public string Statut { get; set; } = string.Empty;
        public decimal MontantTotal => Details.Sum(d => d.SousTotal);
        
        public int FournisseurId { get; set; }
        public string FournisseurNom { get; set; } = string.Empty;
        
        public List<CommandeDetailDto> Details { get; set; } = new();
        
        public string DateFormatee => DateCommande.ToString("dd/MM/yyyy");
        public int NombreArticles => Details.Sum(d => d.Quantite);
    }
}
