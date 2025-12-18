using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    public class DetailsCommandeClientViewModel : ViewModelBase
    {
        public CommandeClientDto Commande { get; }
        
        private ClientDto? client;
        public ClientDto? Client
        {
            get => client;
            set
            {
                client = value;
                NotifyPropertyChanged(nameof(Client));
            }
        }

        public DetailsCommandeClientViewModel(CommandeClientDto commande)
        {
            Commande = commande;
            _ = LoadClientInfo();
        }

        private async Task LoadClientInfo()
        {
            try
            {
                var clients = await HttpClientService.Instance.GetClients();
                Client = clients.FirstOrDefault(c => c.Id == Commande.ClientId);
            }
            catch
            {
                // Gérer l'erreur silencieusement ou afficher un message si nécessaire
            }
        }
    }
}
