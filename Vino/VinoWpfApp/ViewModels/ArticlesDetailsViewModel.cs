using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ArticlesDetailsViewModel : ViewModelBase
    {
        public ArticlesDetailsViewModel(MainViewModel mainViewModel,ArticleDto article)
        {
            _mainViewModel = mainViewModel;
            ArticleCourant = article ?? new ArticleDto();
        }

        private ArticleDto articleCourant = null!;
        public ArticleDto ArticleCourant
        {
            get { return articleCourant; }
            set
            {
                if (articleCourant != value)
                {
                    articleCourant = value;
                    NotifyPropertyChanged(nameof(ArticleCourant));

                    if (articleCourant?.FamilleArticle != null)
                    {
                        articleCourant.FamilleArticle = FamillesArticles?
                            .FirstOrDefault(f => f.Id == ArticleCourant.FamilleArticle?.Id);
                    }

                    if (articleCourant?.Fournisseur != null)
                    {
                        articleCourant.Fournisseur = Fournisseurs?
                            .FirstOrDefault(f => f.Id == articleCourant.Fournisseur.Id);
                    }

                    NotifyPropertyChanged(nameof(FamilleCourante));
                    NotifyPropertyChanged(nameof(FournisseurCourant));
                }
            }
        }

        private readonly MainViewModel _mainViewModel;

        public List<FamilleArticleDto>? FamillesArticles { get => HttpClientService.Instance.FamillesArticles; }

        public FamilleArticleDto? familleCourante = null;
        public FamilleArticleDto? FamilleCourante
        {
            get => ArticleCourant?.FamilleArticle;
            set
            {
                if (familleCourante != value && ArticleCourant != null)
                {
                    familleCourante = value;
                    ArticleCourant.FamilleArticle = familleCourante;
                    NotifyPropertyChanged();
                }
            }
        }
        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; } 

        public FournisseurDto? fournisseurCourant = null;
        public FournisseurDto? FournisseurCourant
        {
            get => ArticleCourant?.Fournisseur;
            set
            {
                if (fournisseurCourant != value && ArticleCourant != null)
                {
                    fournisseurCourant = value;
                    ArticleCourant.Fournisseur = fournisseurCourant;
                    NotifyPropertyChanged();
                }
            }
        }


        [RelayCommand]
        public async Task Enregistrer()
        {
            try
            {
                if (ArticleCourant.Id == 0)
                {
                    // Créer un nouvel article
                    await HttpClientService.Instance.CreateArticle(ArticleCourant);
                }
                else
                {
                    // Modifier l'article existant
                    await HttpClientService.Instance.UpdateArticle(ArticleCourant);
                }
            }
            catch (Exception ex)
            {
                // Gérer l'erreur
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
            }

            _mainViewModel.AfficherArticles();
        }

        [RelayCommand]
        public void Annuler()
        {
            _mainViewModel.AfficherArticles();
        }
    }
}