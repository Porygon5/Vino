using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace VinoModel.Entities
{
    [Table("Clients")]
    public class Client : Utilisateur
    {
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string CodePostal { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;

        public List<CommandeClient>? CommandesClient { get; set; }

        public List<PanierDetail>? PanierDetails {  get; set; }
    }
}
