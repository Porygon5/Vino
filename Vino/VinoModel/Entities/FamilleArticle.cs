using Microsoft.EntityFrameworkCore;

namespace VinoModel.Entities
{
    public class FamilleArticle
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;

        public List<Article>? Articles { get; set; } 
    }
}
