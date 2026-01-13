using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class CriteresFiltreArticleDto
    {
        public List<string> Maisons { get; set; } = new List<string>();
        public List<string> Annees { get; set; } = new List<string>();
        public List<int> FournisseursIds { get; set; } = new List<int>();
        public int? PrixMin { get; set; }
        public int? PrixMax { get; set; }
        public int? Top { get; set; }
    }
}
