namespace VinoModel.Entities
{
    public class CommandeFournisseur
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        public string Statut { get; set; } = string.Empty;

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        public List<Article>? Articles { get; set; }
    }
}
