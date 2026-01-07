using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace VinoModel.Entities
{
    public class CommandeClient
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Statut { get; set; } = string.Empty;
        public string AdresseLivraison { get; set; } = string.Empty;

        [NotMapped]
        public decimal Montant { get; set; }

        public int ClientId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Client? Client { get; set; }

        public List<CommandeClientDetail>? CommandesClients { get; set; }
    }
}
