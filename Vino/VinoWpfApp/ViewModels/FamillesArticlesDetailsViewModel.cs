using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class FamillesArticlesDetailsViewModel : ViewModelBase
    {
        private FamilleArticleDto familleCourante = null!;
        public FamilleArticleDto FamilleCourante
        {
            get { return familleCourante; }
            set
            {
                if (familleCourante != value)
                {
                    familleCourante = value;
                    NotifyPropertyChanged(nameof(FamilleCourante));
                }
            }
        }

        public FamillesArticlesDetailsViewModel(FamilleArticleDto familleArticle)
        {
            FamilleCourante = familleArticle ?? new FamilleArticleDto();
        }

        [RelayCommand]
        public async Task Enregistrer()
        {
            try
            {
                if (FamilleCourante.Id == 0)
                {
                    // Créer un nouvel article
                    await HttpClientService.Instance.CreateFamilleArticle(FamilleCourante);
                }
                else
                {
                    // Modifier l'article existant
                    await HttpClientService.Instance.UpdateFamilleArticle(FamilleCourante);
                }
            }
            catch (Exception ex)
            {
                // Gérer l'erreur
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
            }

            MainViewModel.Instance.AfficherFamillesArticles();
        }

        [RelayCommand]
        public void Annuler()
        {
            MainViewModel.Instance.AfficherFamillesArticles();
        }
    }
}
