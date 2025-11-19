using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace VinoModel.Entities
{
    public class CommandeFournisseur
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime DateCommande { get; set; }
        public string Statut { get; set; } = string.Empty;

        [NotMapped]
        public decimal Montant { get; set; }

        public int FournisseurId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Fournisseur? Fournisseur { get; set; }

        public List<CommandeFournisseurDetail>? CommandeFournisseurDetails { get; set; }
    }
}
