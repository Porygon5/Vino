using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Views;

namespace VinoWpfApp.ViewModels
{
    partial class MainViewModel : ViewModelBase
    {
        public UserControl ControlAffiche { get; set; } = null!;

        private string titre = string.Empty;
        public string Titre
        {
            get
            {
                return titre;
            }
            set
            {
                if (titre != value)
                {
                    titre = value;
                    NotifyPropertyChanged(nameof(Titre));
                }
            }
        }

        [RelayCommand]
        public void AfficherArticles()
        {
            this.Titre = "Articles";
            var viewModel = new ArticlesViewModel(this);
            ControlAffiche = new UcArticles();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherArticleDetails(ArticleDto article)
        {
            this.Titre = $"Détails de l'article - {article.Libelle}";
            var viewModel = new ArticlesDetailsViewModel(this,article);
            ControlAffiche = new UcArticlesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }
    }
}
