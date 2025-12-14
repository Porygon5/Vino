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
        public int Ecart
        {
            get
            {
                return QuantiteApres - QuantiteAvant;
            }
        }
        public ArticleDto? Article { get; set; }

    }
}
