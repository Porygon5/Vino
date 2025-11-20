using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    class ArticlesViewModel : ViewModelBase
    {
        public ObservableCollection<ArticleDto> Articles { get; set; } = null!;

        public List<FamilleArticleDto>? FamillesArticles { get => HttpClientService.Instance.FamillesArticles; }
        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; }

        public ICollectionView Observer { get; set; } = null!;

        public ArticleDto? SelectedArticleDetails { get; set; }

        private string filtre = string.Empty;
        public string Filtre 
        {
            get { return filtre; }
            set
            {
                filtre = value;
                if (string.IsNullOrWhiteSpace(value))
                {
                    Observer.Filter = null;
                }
                else
                {
                    Observer.Filter = obj =>
                    {
                        ArticleDto article = (ArticleDto)obj;
                        return article.Reference.Contains(value, StringComparison.InvariantCultureIgnoreCase)
                            || article.Libelle.Contains(value, StringComparison.InvariantCultureIgnoreCase)
                            || article.Annee.ToString().Contains(value, StringComparison.InvariantCultureIgnoreCase)
                            || article.Maison.Contains(value, StringComparison.InvariantCultureIgnoreCase);
                    };
                }
            }
        }
        public ArticlesViewModel()
        {
            _ = LoadArticlesAsync();
        }

        private async Task LoadArticlesAsync()
        {
            var articles = await HttpClientService.Instance.GetArticles();

            Articles = new ObservableCollection<ArticleDto>(articles);

            Observer = CollectionViewSource.GetDefaultView(Articles);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(SelectedArticleDetails));
            };

            NotifyPropertyChanged(nameof(Articles));
        }
    }
}
