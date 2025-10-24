using Microsoft.EntityFrameworkCore;

namespace VinoModel.Entities
{
    public class Fournisseur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;

        public List<Article>? Articles { get; set; }

        public List<CommandeFournisseur>? CommandesFournisseur { get; set; }
    }
}

