using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoModel.Entities
{
    public class Inventaire
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool EstClos { get; set; }

        public List<InventaireDetail>? InventaireDetails { get; set; }
    }
}
