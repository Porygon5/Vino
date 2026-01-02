using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ClientsDetailsViewModel : ViewModelBase
    {
        public ClientsDetailsViewModel(ClientDto client)
        {
            ClientCourant = client ?? new ClientDto();
        }

        private ClientDto clientCourant = null!;
        public ClientDto ClientCourant
        {
            get { return clientCourant; }
            set
            {
                if (clientCourant != value)
                {
                    clientCourant = value;
                    NotifyPropertyChanged(nameof(ClientCourant));
                }
            }
        }

        [RelayCommand]
        public async Task Enregistrer()
        {
            try
            {
                if (ClientCourant.Id == 0)
                {
                    // Créer un nouvel article
                    await HttpClientService.Instance.CreateClient(ClientCourant);
                }
                else
                {
                    // Modifier l'article existant
                    await HttpClientService.Instance.UpdateClient(ClientCourant);
                }
            }
            catch (Exception ex)
            {
                // Gérer l'erreur
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
            }

            MainViewModel.Instance.AfficherClients();
        }

        [RelayCommand]
        public void Annuler()
        {
            MainViewModel.Instance.AfficherClients();
        }
    }
}
