using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class ArticleSearchResultDto
    {
        public int Id { get; set; }
        public required string Reference { get; set; }
        public required string Libelle { get; set; }
        public decimal PrixUnitaireClient { get; set; }
        public int QuantiteActuelle { get; set; }
        public required string FamilleLibelle { get; set; }
        public string? ImageUrl { get; set; }
    }
}
