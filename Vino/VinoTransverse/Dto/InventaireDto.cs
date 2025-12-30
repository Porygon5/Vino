using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class InventaireDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool EstClos { get; set; }

        public List<InventaireDetailDto>? InventaireDetails { get; set; }
    }
}
