using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ClientsViewModel : ViewModelBase
    {
        public ClientsViewModel()
        {
            _ = LoadClientsAsync();
        }

        public ObservableCollection<ClientDto> Clients { get; set; } = null!;
        public ClientDto? ClientCourant
        {
            get => Observer?.CurrentItem == null ? null : (ClientDto?)Observer?.CurrentItem!;
        }

        //observer permet de trier/filtrer, savoir quel objet est sélectionné
        public ICollectionView Observer { get; set; } = null!;

        #region filtres
        // filtre des articles sur référence,libellé,année,maison
        private string filtre = string.Empty;
        public string Filtre
        {
            get { return filtre; }
            set
            {
                if (filtre != value)
                {
                    filtre = value;
                    ApplyFilters();
                    NotifyPropertyChanged(nameof(Filtre));
                }
            }
        }
        private void ApplyFilters()
        {
            Observer.Filter = AllFilters;
            Observer.Refresh();
        }

        private bool AllFilters(object obj)
        {
            if (obj is not ClientDto client)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtre))
            {

                if (!client.Nom.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !client.Prenom.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !client.Email.ToString().Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !client.Telephone.Contains(filtre, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        [RelayCommand]
        public void ResetFiltres()
        {
            Filtre = string.Empty;
        }
        #endregion

        private async Task LoadClientsAsync()
        {
            var clients = await HttpClientService.Instance.GetClients();

            Clients = new ObservableCollection<ClientDto>(clients);

            Observer = CollectionViewSource.GetDefaultView(Clients);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(ClientCourant));
            };

            NotifyPropertyChanged(nameof(Clients));

            Observer.MoveCurrentTo(null);
        }

        [RelayCommand]
        public async Task Actualiser()
        {
            await LoadClientsAsync();
            ApplyFilters();
            NotificationService.Instance.Success("Liste des clients actualisée");
        }

        [RelayCommand]
        public void ModifierClient()
        {
            if (ClientCourant == null)
            {
                return;
            }

            MainViewModel.Instance.AfficherClientDetails(ClientCourant);
        }

        [RelayCommand]
        public async Task SupprimerClient()
        {
            if (ClientCourant == null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'article '{ClientCourant.Nom}' ?",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var nom = $"{ClientCourant.Prenom} {ClientCourant.Nom}";
                await HttpClientService.Instance.DeleteClient(ClientCourant.Id);
                Clients.Remove(ClientCourant);
                ApplyFilters();
                NotificationService.Instance.Success($"Client '{nom}' supprimé");
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
            }
        }

        [RelayCommand]
        public void NouveauArticle()
        {
            var emptyClient = new ClientDto();
            MainViewModel.Instance.AfficherClientDetails(emptyClient);
        }
    }
}
