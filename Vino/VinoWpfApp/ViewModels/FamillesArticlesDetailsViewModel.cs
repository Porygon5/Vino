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
                    await HttpClientService.Instance.CreateFamilleArticle(FamilleCourante);
                    NotificationService.Instance.Success($"Famille '{FamilleCourante.Libelle}' créée");
                }
                else
                {
                    await HttpClientService.Instance.UpdateFamilleArticle(FamilleCourante);
                    NotificationService.Instance.Success($"Famille '{FamilleCourante.Libelle}' modifiée");
                }
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
                return;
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
