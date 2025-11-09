using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoModel.Entities
{
    public class CommandeFournisseurDetail
    {
        public int Id { get; set; }
        public int Quantite { get; set; }

        public int ArticleId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Article? Article { get; set; }
        public int CommandeFournisseurId { get; set; }
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public CommandeFournisseur? CommandeFournisseur { get; set; }
    }
}
