using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoModel.Entities
{
    public class CommandeClientDetail
    {

        public int Id { get; set; }
        public int Quantite { get; set; }

        public bool Carton { get; set; }

        public int ArticleId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]

        public Article? Article { get; set; }
        public int CommandeClientId { get; set; }
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public CommandeClient? CommandeClient { get; set; }
    }
}
