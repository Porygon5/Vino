using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using Nimbus2025Wpf.Services;
using VinoTransverse.Dto;

namespace VinoWpfApp.ViewModels
{
    class ArticlesViewModel : ViewModelBase
    {
        public ObservableCollection<ArticleDto> Articles { get; set; } = null!;

        public ICollectionView Observer { get; set; } = null!;

        public ArticlesViewModel()
        {
            _ = LoadArticlesAsync();
        }

        private async Task LoadArticlesAsync()
        {
            var articles = await HttpClientService.Instance.GetArticles();

            Articles = new ObservableCollection<ArticleDto>(articles);

            Observer = CollectionViewSource.GetDefaultView(Articles);

            Observer.SortDescriptions.Add(
                new SortDescription(nameof(ArticleDto.Libelle), ListSortDirection.Descending)
            );

            //Observer.CurrentChanged += (sender, e) =>
            //{
            //    NotifyPropertyChanged(nameof(SelectedAeroportDetails));
            //};

            NotifyPropertyChanged(nameof(Articles));
        }
    }
}
