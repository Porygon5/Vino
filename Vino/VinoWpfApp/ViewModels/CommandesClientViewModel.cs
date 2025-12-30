using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;
using VinoWpfApp.Views;

namespace VinoWpfApp.ViewModels
{
    partial class CommandesClientViewModel : ViewModelBase
    {
        public ObservableCollection<CommandeClientDto> Commandes { get; set; } = new();
        public ICollectionView Observer { get; set; } = null!;

        public List<ClientDto>? Clients { get => HttpClientService.Instance.Clients; }



        public CommandesClientViewModel()
        {
            _ = LoadCommandesAsync();
        }

        private async Task LoadCommandesAsync()
        {
            try
            {
                var commandes = await HttpClientService.Instance.GetCommandesClient();
                Commandes = new ObservableCollection<CommandeClientDto>(commandes);

                Observer = CollectionViewSource.GetDefaultView(Commandes);
                NotifyPropertyChanged(nameof(Commandes));
                NotifyPropertyChanged(nameof(Observer));
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Erreur lors du chargement des commandes : {ex.Message}",
                    "Erreur", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }



        [RelayCommand]
        private async Task Actualiser()
        {
            await LoadCommandesAsync();
        }

        [RelayCommand]
        private void NouvelleCommande()
        {
            // Créer une nouvelle commande vide
            var nouvelleCommande = new CommandeClientDto
            {
                Id = 0,  // ID = 0 indique une nouvelle commande
                Reference = $"CC-{DateTime.Now:yyyyMMddHHmmss}",
                Date = DateTime.UtcNow,
                Statut = "En attente",
                ClientId = 0,
                Details = new ObservableCollection<CommandeDetailDto>()
            };

            // Ouvrir la page de détails avec la commande vide
            MainViewModel.Instance.AfficherCommandeClientDetails(nouvelleCommande);
        }

        [RelayCommand]
        private void ModifierCommande(CommandeClientDto? commande)
        {   // Si le param est passé, on l'utilise, sinon on prend l'élément courant de l'observer
            if (commande == null && Observer?.CurrentItem != null)
            {
                commande = (CommandeClientDto)Observer.CurrentItem;
            }

            if (commande == null ) return;

            MainViewModel.Instance.AfficherCommandeClientDetails(commande);
        }

        [RelayCommand]
        private async Task SupprimerCommande(CommandeClientDto? commande)
        {
            if (commande == null) return;

            var result = System.Windows.MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer la commande {commande.Reference} ?",
                "Confirmation",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await HttpClientService.Instance.DeleteCommandeClient(commande.Id);
                    await LoadCommandesAsync();
                    System.Windows.MessageBox.Show("Commande supprimée avec succès",
                        "Succès", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Erreur : {ex.Message}",
                        "Erreur", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
    }
}
