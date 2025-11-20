using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ArticlesDetailsViewModel : ViewModelBase
    {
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
                }
            }
        }

        public ArticlesDetailsViewModel(ArticleDto article)
        {
                ArticleCourant = article ?? new ArticleDto();
        }

        //[RelayCommand]
        //public async Task Enregistrer()
        //{
        //    try
        //    {
        //        if (ArticleCourant.Id == 0)
        //        {
        //            // Créer un nouvel article
        //            await HttpClientService.Instance.CreateArticle(ArticleCourant);
        //        }
        //        else
        //        {
        //            // Modifier l'article existant
        //            await HttpClientService.Instance.UpdateArticle(ArticleCourant);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Gérer l'erreur
        //        System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
        //    }
        //}

        [RelayCommand]
        public void Annuler()
        {
            // La navigation arrière sera gérée par MainViewModel si nécessaire
        }
    }
}