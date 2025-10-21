namespace VinoModel.Entities
{
    public class CommandeClient
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Statut { get; set; } = string.Empty;
        public decimal Montant { get; set; }

        public int IdClient { get; set; }
        public Client? Client { get; set; }

        public List<Article>? Articles { get; set; } 
    }
}
