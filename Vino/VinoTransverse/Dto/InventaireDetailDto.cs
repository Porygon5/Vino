using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;

namespace VinoTransverse.Dto
{
    public class InventaireDetailDto
    {
        public int Id { get; set; }
        public int QuantiteAvant { get; set; }
        public int QuantiteApres { get; set; }

        [NotMapped]
        public int Ecart { get; set; }

        public ArticleDto? Article { get; set; }

        public int InventaireId { get; set; }
    }
}
