using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class CommandesFournisseurDetailsViewModel : ViewModelBase
    {
        private readonly bool _isNewCommande;

        public CommandeFournisseurDto Commande { get; set; }
        public ObservableCollection<CommandeDetailDto> Details { get; set; }

        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; }
        public List<ArticleDto>? Articles { get; private set; }

        public List<string> Statuts { get; } = new() { "En attente", "Livrée", "Annulée" };

        private FournisseurDto? fournisseurCourant;
        public FournisseurDto? FournisseurCourant
        {
            get => fournisseurCourant;
            set
            {
                fournisseurCourant = value;
                NotifyPropertyChanged(nameof(FournisseurCourant));
                if (fournisseurCourant != null)
                {
                    Commande.FournisseurId = fournisseurCourant.Id;
                    Commande.FournisseurNom = fournisseurCourant.Nom;
                    _ = LoadArticlesDuFournisseur();
                }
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

        public decimal MontantTotal => Details?.Sum(d => d.SousTotal) ?? 0;

        public CommandesFournisseurDetailsViewModel(CommandeFournisseurDto commande)
        {
            _isNewCommande = commande.Id == 0;
            Commande = commande;
            Details = new ObservableCollection<CommandeDetailDto>(commande.Details);

            _ = LoadArticles();
            LoadFournisseur();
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
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
            }
        }

        private void LoadFournisseur()
        {
            if (Commande.FournisseurId > 0)
            {
                FournisseurCourant = Fournisseurs?.FirstOrDefault(f => f.Id == Commande.FournisseurId);
            }
        }

        private async Task LoadArticlesDuFournisseur()
        {
            if (FournisseurCourant == null)
            {
                Articles = await HttpClientService.Instance.GetArticles();
            }
            else
            {
                var tousLesArticles = await HttpClientService.Instance.GetArticles();
                Articles = tousLesArticles.Where(a => a.Fournisseur?.Id == FournisseurCourant.Id).ToList();
            }
            NotifyPropertyChanged(nameof(Articles));
        }

        [RelayCommand]
        private void AjouterArticle()
        {
            if (ArticleSelectionne == null)
            {
                NotificationService.Instance.Warning("Veuillez sélectionner un article");
                return;
            }

            if (Articles == null || Articles.Count == 0)
            {
                NotificationService.Instance.Warning("Aucun article disponible");
                return;
            }

            var ligneExistante = Details.FirstOrDefault(d => d.ArticleId == ArticleSelectionne.Id);
            if (ligneExistante != null)
            {
                ligneExistante.Quantite += Quantite;
            }
            else
            {
                Details.Add(new CommandeDetailDto
                {
                    ArticleId = ArticleSelectionne.Id,
                    ArticleReference = ArticleSelectionne.Reference,
                    ArticleLibelle = ArticleSelectionne.Libelle,
                    PrixUnitaire = ArticleSelectionne.PrixUnitaireFournisseur,
                    Quantite = Quantite
                });
            }

            ArticleSelectionne = null;
            Quantite = 1;
            NotifyPropertyChanged(nameof(MontantTotal));
        }

        [RelayCommand]
        private void SupprimerArticle(CommandeDetailDto? detail)
        {
            if (detail != null)
            {
                Details.Remove(detail);
                NotifyPropertyChanged(nameof(MontantTotal));
            }
        }

        [RelayCommand]
        private async Task Enregistrer()
        {
            if (FournisseurCourant == null)
            {
                NotificationService.Instance.Warning("Veuillez sélectionner un fournisseur");
                return;
            }

            if (string.IsNullOrWhiteSpace(Commande.Statut))
            {
                NotificationService.Instance.Warning("Veuillez sélectionner un statut");
                return;
            }

            if (!Details.Any())
            {
                NotificationService.Instance.Warning("Ajoutez au moins un article");
                return;
            }

            try
            {
                Commande.Details = Details.ToList();
                Commande.DateCommande = DateTime.SpecifyKind(Commande.DateCommande, DateTimeKind.Utc);

                if (_isNewCommande)
                {
                    var entite = new VinoModel.Entities.CommandeFournisseur
                    {
                        Reference = Commande.Reference,
                        DateCommande = Commande.DateCommande,
                        Statut = Commande.Statut,
                        FournisseurId = Commande.FournisseurId,
                        CommandeFournisseurDetails = Details.Select(d => new VinoModel.Entities.CommandeFournisseurDetail
                        {
                            ArticleId = d.ArticleId,
                            Quantite = d.Quantite
                        }).ToList()
                    };

                    await HttpClientService.Instance.PostCommandeFournisseurEntity(entite);
                    NotificationService.Instance.Success($"Commande {Commande.Reference} créée");
                }
                else
                {
                    await HttpClientService.Instance.PutCommandeFournisseur(Commande.Id, Commande);
                    NotificationService.Instance.Success($"Commande {Commande.Reference} modifiée");
                }

                MainViewModel.Instance.AfficherCommandesFournisseur();
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
            }
        }

        [RelayCommand]
        private void Annuler()
        {
            MainViewModel.Instance.AfficherCommandesFournisseur();
        }
    }
}
