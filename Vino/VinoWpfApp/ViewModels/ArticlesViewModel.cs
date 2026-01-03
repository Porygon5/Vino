using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ArticlesViewModel : ViewModelBase
    {

        //constructeur
        public ArticlesViewModel()
        {
            _ = LoadArticlesAsync();
        }

        public ObservableCollection<ArticleDto> Articles { get; set; } = null!;

        public List<FamilleArticleDto>? FamillesArticles { get => HttpClientService.Instance.FamillesArticles; }
        public List<FournisseurDto>? Fournisseurs { get => HttpClientService.Instance.Fournisseurs; }


        public FamilleArticleDto? familleCourante = null;
        public FamilleArticleDto? FamilleCourante
        {
            get { return familleCourante; }
            set
            {
                if (familleCourante != value)
                {
                    familleCourante = value;
                    ApplyFilters();
                    NotifyPropertyChanged(nameof(FamilleCourante));
                }
            }
        }

        public FournisseurDto? fournisseurCourant = null;
        public FournisseurDto? FournisseurCourant
        {
            get { return fournisseurCourant; }
            set
            {
                if (fournisseurCourant != value)
                {
                    fournisseurCourant = value;
                    ApplyFilters();
                    NotifyPropertyChanged(nameof(FournisseurCourant));
                }
            }
        }

        //observer permet de trier/filtrer, savoir quel objet est sélectionné
        public ICollectionView Observer { get; set; } = null!;

        //article sélectionné
        public ArticleDto? ArticleCourant
        {
            get => Observer?.CurrentItem == null ? null : (ArticleDto?)Observer?.CurrentItem!;
        }

        #region filtres
        // filtre des articles sur référence,libellé,année,maison
        private string filtre = string.Empty;
        public string Filtre
        {
            get { return filtre; }
            set
            {
                if (filtre != value)
                {
                    filtre = value;
                    ApplyFilters();
                    NotifyPropertyChanged(nameof(Filtre));
                }
            }
        }
        private void ApplyFilters()
        {
            Observer.Filter = AllFilters;
            Observer.Refresh();
        }

        private bool AllFilters(object obj)
        {
            if (obj is not ArticleDto article)
            {
                return false;
            }

            if (familleCourante != null && article.FamilleArticle?.Libelle != familleCourante.Libelle)
            {
                return false;
            }

            if (fournisseurCourant != null && article.Fournisseur?.Nom != fournisseurCourant.Nom)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtre))
            {

                if (!article.Reference.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !article.Libelle.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !article.Annee.ToString().Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !article.Maison.Contains(filtre, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        [RelayCommand]
        public void ResetFiltres()
        {
            FamilleCourante = null;
            FournisseurCourant = null;
            Filtre = string.Empty;
        }
        #endregion

        private async Task LoadArticlesAsync()
        {
            var articles = await HttpClientService.Instance.GetArticles();

            Articles = new ObservableCollection<ArticleDto>(articles);

            Observer = CollectionViewSource.GetDefaultView(Articles);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(ArticleCourant));
            };

            NotifyPropertyChanged(nameof(Articles));

            Observer.MoveCurrentTo(null);

        }


        [RelayCommand]
        public async Task Actualiser()
        {
            await LoadArticlesAsync();
            ApplyFilters();
            NotificationService.Instance.Success("Liste des articles actualisée");
        }

        [RelayCommand]
        public void ModifierArticle()
        {
            if (ArticleCourant == null)
            {
                return;
            }

            MainViewModel.Instance.AfficherArticleDetails(ArticleCourant);
        }

        [RelayCommand]
        public async Task SupprimerArticle()
        {
            if (ArticleCourant == null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'article '{ArticleCourant.Libelle}' ?",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                await HttpClientService.Instance.DeleteArticle(ArticleCourant.Id);
                var libelle = ArticleCourant.Libelle;
                Articles.Remove(ArticleCourant);
                ApplyFilters();
                NotificationService.Instance.Success($"Article '{libelle}' supprimé");
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur lors de la suppression : {ex.Message}");
            }
        }

        [RelayCommand]
        public void NouveauArticle()
        {
            var emptyArticle = new ArticleDto();
            MainViewModel.Instance.AfficherArticleDetails(emptyArticle);
        }
    }
}
