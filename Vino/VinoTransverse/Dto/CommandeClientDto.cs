using System.Collections.ObjectModel;

namespace VinoTransverse.Dto
{
    public class CommandeClientDto
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Statut { get; set; } = string.Empty;
        public string AdresseLivraison { get; set; } = string.Empty;
        public decimal MontantTotal => Details.Sum(d => d.SousTotal);

        public int ClientId { get; set; }
        public string ClientNom { get; set; } = string.Empty;
        public string ClientPrenom { get; set; } = string.Empty;

        public ObservableCollection<CommandeDetailDto> Details { get; set; } = new();

        public string DateFormatee => Date.ToString("dd/MM/yyyy");
        public string ClientComplet => $"{ClientPrenom} {ClientNom}";
        public int NombreArticles => Details.Sum(d => d.Quantite);
    }
}
