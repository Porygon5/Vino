using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class CommandesFournisseurViewModel : ViewModelBase
    {
        public ObservableCollection<CommandeFournisseurDto> Commandes { get; set; } = new();
        public ICollectionView Observer { get; set; } = null!;

        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; }

        private string filtre = string.Empty;
        public string Filtre
        {
            get { return filtre; }
            set
            {
                filtre = value;
                NotifyPropertyChanged(nameof(Filtre));
                AppliquerFiltres();
            }
        }

        private string? statutFiltre;
        public string? StatutFiltre
        {
            get { return statutFiltre; }
            set
            {
                statutFiltre = value;
                NotifyPropertyChanged(nameof(StatutFiltre));
                AppliquerFiltres();
            }
        }

        private FournisseurDto? fournisseurFiltre;
        public FournisseurDto? FournisseurFiltre
        {
            get { return fournisseurFiltre; }
            set
            {
                fournisseurFiltre = value;
                NotifyPropertyChanged(nameof(FournisseurFiltre));
                AppliquerFiltres();
            }
        }

        public List<string> StatutsDisponibles { get; } = new() 
        { 
            "En attente", 
            "Livrée", 
            "Annulée" 
        };

        public CommandesFournisseurViewModel()
        {
            _ = LoadCommandesAsync();
        }

        private async Task LoadCommandesAsync()
        {
            try
            {
                var commandes = await HttpClientService.Instance.GetCommandesFournisseur();
                Commandes = new ObservableCollection<CommandeFournisseurDto>(commandes);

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

        private void AppliquerFiltres()
        {
            if (Observer == null) return;

            Observer.Filter = obj =>
            {
                CommandeFournisseurDto commande = (CommandeFournisseurDto)obj;

                bool matchFiltre = string.IsNullOrWhiteSpace(Filtre) ||
                    commande.Reference.Contains(Filtre, StringComparison.InvariantCultureIgnoreCase) ||
                    commande.FournisseurNom.Contains(Filtre, StringComparison.InvariantCultureIgnoreCase);

                bool matchStatut = string.IsNullOrWhiteSpace(StatutFiltre) ||
                    commande.Statut == StatutFiltre;

                bool matchFournisseur = FournisseurFiltre == null ||
                    commande.FournisseurId == FournisseurFiltre.Id;

                return matchFiltre && matchStatut && matchFournisseur;
            };
        }

        [RelayCommand]
        private void ResetFiltres()
        {
            Filtre = string.Empty;
            StatutFiltre = null;
            FournisseurFiltre = null;
        }

        [RelayCommand]
        private async Task Actualiser()
        {
            await LoadCommandesAsync();
        }

        [RelayCommand]
        private void NouvelleCommande()
        {
            var nouvelleCommande = new CommandeFournisseurDto
            {
                Id = 0,
                Reference = $"CF-{DateTime.UtcNow:yyyyMMddHHmmss}",
                DateCommande = DateTime.UtcNow,
                Statut = "En attente",
                FournisseurId = 0,
                Details = new List<CommandeDetailDto>()
            };

            MainViewModel.Instance.AfficherCommandeFournisseurDetails(nouvelleCommande);
        }

        [RelayCommand]
        private void ModifierCommande(CommandeFournisseurDto? commande)
        {
            if (commande == null && Observer?.CurrentItem != null)
            {
                commande = (CommandeFournisseurDto)Observer.CurrentItem;
            }

            if (commande == null) return;

            MainViewModel.Instance.AfficherCommandeFournisseurDetails(commande);
        }

        [RelayCommand]
        private async Task ChangerStatut(CommandeFournisseurDto? commande)
        {
            if (commande == null) return;

            try
            {
                commande.Statut = commande.Statut == "En attente" ? "Livrée" : "En attente";
                await HttpClientService.Instance.PutCommandeFournisseur(commande.Id, commande);
                await LoadCommandesAsync();
                System.Windows.MessageBox.Show($"Statut changé en '{commande.Statut}'",
                    "Succès", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Erreur : {ex.Message}",
                    "Erreur", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void VoirDetails(CommandeFournisseurDto? commande)
        {
            if (commande == null) return;
            
            string details = $"Commande : {commande.Reference}\n";
            details += $"Fournisseur : {commande.FournisseurNom}\n";
            details += $"Date : {commande.DateFormatee}\n";
            details += $"Statut : {commande.Statut}\n";
            details += $"Montant : {commande.MontantTotal:C2}\n\n";
            details += "Articles :\n";
            
            foreach (var detail in commande.Details)
            {
                details += $"- {detail.ArticleLibelle} x {detail.Quantite} = {detail.SousTotal:C2}\n";
            }

            System.Windows.MessageBox.Show(details, "Détails de la commande",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        [RelayCommand]
        private async Task SupprimerCommande(CommandeFournisseurDto? commande)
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
                    await HttpClientService.Instance.DeleteCommandeFournisseur(commande.Id);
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
