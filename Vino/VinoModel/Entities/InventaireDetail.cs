using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoModel.Entities
{
    public class InventaireDetail
    {
        public int Id { get; set; }
        public int QuantiteAvant { get; set; }
        public int QuantiteApres { get; set; }

        [NotMapped]
        public int Ecart { get; set; }

        public int ArticleId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Article? Article { get; set; }
        public int InventaireId { get; set; }
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public Inventaire? Inventaire { get; set; }
    }
}
