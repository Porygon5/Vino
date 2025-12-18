using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    class FamillesViewModel : ViewModelBase
    {
        public ObservableCollection<FamilleArticleDto> Familles { get; set; } = null!;

        public ICollectionView Observer { get; set; } = null!;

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
                        FamilleArticleDto article = (FamilleArticleDto)obj;
                        return article.Libelle.Contains(value, StringComparison.InvariantCultureIgnoreCase);
                    };
                }
            }
        }
        public FamillesViewModel()
        {
            _ = LoadArticlesAsync();
        }

        private async Task LoadArticlesAsync()
        {
            var familles = await HttpClientService.Instance.GetFamillesArticles();

            Familles = new ObservableCollection<FamilleArticleDto>(familles);

            Observer = CollectionViewSource.GetDefaultView(Familles);

            NotifyPropertyChanged(nameof(Familles));
        }
    }
}
