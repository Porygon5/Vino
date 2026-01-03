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
                var nom = $"{ClientCourant.Prenom} {ClientCourant.Nom}";
                if (ClientCourant.Id == 0)
                {
                    await HttpClientService.Instance.CreateClient(ClientCourant);
                    NotificationService.Instance.Success($"Client '{nom}' créé");
                }
                else
                {
                    await HttpClientService.Instance.UpdateClient(ClientCourant);
                    NotificationService.Instance.Success($"Client '{nom}' modifié");
                }
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
                return;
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
