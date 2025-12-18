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
            var dialog = new NouvelleCommandeClientDialog();
            if (dialog.ShowDialog() == true)
            {
                _ = LoadCommandesAsync();
            }
        }

        [RelayCommand]
        private void ModifierCommande(CommandeClientDto? commande)
        {
            if (commande == null) return;
            
            var dialog = new ModifierCommandeClientDialog(commande);
            if (dialog.ShowDialog() == true)
            {
                _ = LoadCommandesAsync();
            }
        }

        [RelayCommand]
        private async Task ChangerStatut(CommandeClientDto? commande)
        {
            if (commande == null) return;

            if (commande.Statut == "Livrée")
            {
                System.Windows.MessageBox.Show("Cette commande est déjà livrée.", "Info", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return;
            }

            try
            {
                commande.Statut = "Livrée";
                await HttpClientService.Instance.PutCommandeClient(commande.Id, commande);
                await LoadCommandesAsync();
                System.Windows.MessageBox.Show($"Commande marquée comme livrée",
                    "Succès", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Erreur : {ex.Message}",
                    "Erreur", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void VoirDetails(CommandeClientDto? commande)
        {
            if (commande == null) return;

            var dialog = new DetailsCommandeClientDialog(commande, commande.Details);
            dialog.ShowDialog();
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
