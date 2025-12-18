using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class NouvelleCommandeClientViewModel : ViewModelBase
    {
        public ObservableCollection<LigneCommandeDto> LignesCommande { get; set; } = new();
        
        public List<ClientDto>? Clients { get => HttpClientService.Instance.Clients; }
        public List<ArticleDto>? Articles { get; private set; }

        private ClientDto? clientSelectionne;
        public ClientDto? ClientSelectionne
        {
            get => clientSelectionne;
            set
            {
                clientSelectionne = value;
                NotifyPropertyChanged(nameof(ClientSelectionne));
            }
        }

        private ArticleDto? articleSelectionne;
        public ArticleDto? ArticleSelectionne
        {
            get => articleSelectionne;
            set
            {
                articleSelectionne = value;
                NotifyPropertyChanged(nameof(ArticleSelectionne));
            }
        }

        private int quantite = 1;
        public int Quantite
        {
            get => quantite;
            set
            {
                quantite = value;
                NotifyPropertyChanged(nameof(Quantite));
            }
        }

        public decimal MontantTotal => LignesCommande.Sum(l => l.SousTotal);

        private DateTime dateCommande = DateTime.UtcNow;
        public DateTime DateCommande
        {
            get => dateCommande;
            set
            {
                dateCommande = value;
                NotifyPropertyChanged(nameof(DateCommande));
            }
        }

        public NouvelleCommandeClientViewModel()
        {
            _ = LoadArticles();
        }

        private async Task LoadArticles()
        {
            try
            {
                var articles = await HttpClientService.Instance.GetArticles();
                Articles = articles;
                NotifyPropertyChanged(nameof(Articles));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des articles : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void AjouterLigne()
        {
            if (ArticleSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un article", "Attention", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Quantite <= 0)
            {
                MessageBox.Show("La quantité doit être supérieure à 0", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier le stock (optionnel mais recommandé pour client)
            if (ArticleSelectionne.QuantiteActuelle < Quantite)
            {
                MessageBox.Show($"Stock insuffisant. Stock actuel : {ArticleSelectionne.QuantiteActuelle}", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier si l'article n'est pas déjà dans la liste
            var ligneExistante = LignesCommande.FirstOrDefault(l => l.ArticleId == ArticleSelectionne.Id);
            if (ligneExistante != null)
            {
                if (ArticleSelectionne.QuantiteActuelle < ligneExistante.Quantite + Quantite)
                {
                    MessageBox.Show($"Stock insuffisant pour l'ajout. Stock actuel : {ArticleSelectionne.QuantiteActuelle}", "Attention",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                ligneExistante.Quantite += Quantite;
            }
            else
            {
                LignesCommande.Add(new LigneCommandeDto
                {
                    ArticleId = ArticleSelectionne.Id,
                    ArticleReference = ArticleSelectionne.Reference,
                    ArticleLibelle = ArticleSelectionne.Libelle,
                    PrixUnitaire = ArticleSelectionne.PrixUnitaireClient, // Prix Client !
                    Quantite = Quantite
                });
            }

            // Réinitialiser
            ArticleSelectionne = null;
            Quantite = 1;
            
            NotifyPropertyChanged(nameof(MontantTotal));
        }

        [RelayCommand]
        private void SupprimerLigne(LigneCommandeDto? ligne)
        {
            if (ligne != null)
            {
                LignesCommande.Remove(ligne);
                NotifyPropertyChanged(nameof(MontantTotal));
            }
        }

        public async Task<bool> Valider()
        {
            if (ClientSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un client", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!LignesCommande.Any())
            {
                MessageBox.Show("Veuillez ajouter au moins un article", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                var commande = new CommandeClientDto
                {
                    Reference = $"CC-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    Date = DateCommande,
                    Statut = "En attente",
                    ClientId = ClientSelectionne.Id,
                    Details = LignesCommande.Select(l => new CommandeDetailDto
                    {
                        ArticleId = l.ArticleId,
                        Quantite = l.Quantite,
                        PrixUnitaire = l.PrixUnitaire
                    }).ToList()
                };

                await HttpClientService.Instance.PostCommandeClient(commande);
                
                MessageBox.Show("Commande créée avec succès !", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création de la commande : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}
