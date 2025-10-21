namespace VinoModel.Entities
{
    public class Fournisseur
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;

        public List<Article>? articles { get; set; }
        public List<CommandeFournisseur>? CommandesFournisseur { get; set; }
    }
}

