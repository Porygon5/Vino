using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class OptionsFiltreArticleDto
    {
        public List<string> Maisons { get; set; } = new List<string>();
        public List<string> Annees { get; set; } = new List<string>();
        public List<FournisseurDto> Fournisseurs { get; set; } = new List<FournisseurDto>();
    }
}
