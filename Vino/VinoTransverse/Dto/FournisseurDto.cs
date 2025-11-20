using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class FournisseurDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
    }
}
