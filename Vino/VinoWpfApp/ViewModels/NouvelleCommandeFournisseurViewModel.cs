using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class NouvelleCommandeFournisseurViewModel : ViewModelBase
    {
        public ObservableCollection<LigneCommandeDto> LignesCommande { get; set; } = new();
        
        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; }
        public List<ArticleDto>? Articles { get; private set; }

        private FournisseurDto? fournisseurSelectionne;
        public FournisseurDto? FournisseurSelectionne
        {
            get => fournisseurSelectionne;
            set
            {
                fournisseurSelectionne = value;
                NotifyPropertyChanged(nameof(FournisseurSelectionne));
                _ = LoadArticlesDuFournisseur();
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

        public NouvelleCommandeFournisseurViewModel()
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

        private async Task LoadArticlesDuFournisseur()
        {
            if (FournisseurSelectionne == null)
            {
                Articles = await HttpClientService.Instance.GetArticles();
            }
            else
            {
                var tousLesArticles = await HttpClientService.Instance.GetArticles();
                Articles = tousLesArticles.Where(a => a.Fournisseur?.Id == FournisseurSelectionne.Id).ToList();
            }
            NotifyPropertyChanged(nameof(Articles));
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

            // Vérifier si l'article n'est pas déjà dans la liste
            var ligneExistante = LignesCommande.FirstOrDefault(l => l.ArticleId == ArticleSelectionne.Id);
            if (ligneExistante != null)
            {
                ligneExistante!.Quantite += Quantite;
            }
            else
            {
                LignesCommande.Add(new LigneCommandeDto
                {
                    ArticleId = ArticleSelectionne.Id,
                    ArticleReference = ArticleSelectionne.Reference,
                    ArticleLibelle = ArticleSelectionne.Libelle,
                    PrixUnitaire = ArticleSelectionne.PrixUnitaireFournisseur,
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
            if (FournisseurSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un fournisseur", "Attention",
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
                // Créer l'entité CommandeFournisseur avec ses détails
                var commande = new VinoModel.Entities.CommandeFournisseur
                {
                    Reference = $"CF-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    DateCommande = DateTime.SpecifyKind(DateCommande, DateTimeKind.Utc),
                    Statut = "En attente",
                    FournisseurId = FournisseurSelectionne.Id,
                    CommandeFournisseurDetails = LignesCommande.Select(l => new VinoModel.Entities.CommandeFournisseurDetail
                    {
                        ArticleId = l.ArticleId,
                        Quantite = l.Quantite
                    }).ToList()
                };

                await HttpClientService.Instance.PostCommandeFournisseurEntity(commande);
                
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
