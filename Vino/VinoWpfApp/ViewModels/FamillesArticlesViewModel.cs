using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class FamillesArticlesViewModel : ViewModelBase
    {
        //constructeur
        public FamillesArticlesViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            _ = LoadFamillesArticlesAsync();
        }
        private readonly MainViewModel _mainViewModel;

        //liste des familles
        public ObservableCollection<FamilleArticleDto> FamillesArticles { get; set; } = null!;

        //observer permet de trier/filtrer, savoir quel objet est sélectionné
        public ICollectionView Observer { get; set; } = null!;

        //famille sélectionnée
        public FamilleArticleDto? FamilleCourante
        {
            get => Observer?.CurrentItem == null ? null : (FamilleArticleDto?)Observer?.CurrentItem!;
        }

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

        //charger les familles d'articles
        private async Task LoadFamillesArticlesAsync()
        {
            var famillesArticles = await HttpClientService.Instance.GetFamillesArticles();

            FamillesArticles = new ObservableCollection<FamilleArticleDto>(famillesArticles);

            Observer = CollectionViewSource.GetDefaultView(FamillesArticles);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(FamilleCourante));
            };

            NotifyPropertyChanged(nameof(FamillesArticles));

            Observer.MoveCurrentTo(null);

        }

        //appliquer les filtres
        private void ApplyFilters()
        {
            Observer.Filter = AllFilters;
            Observer.Refresh();
        }

        //vérifier tous les filtres
        private bool AllFilters(object obj)
        {
            if (obj is not FamilleArticleDto article)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtre))
            {

                if (!article.Libelle.Contains(filtre, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        [RelayCommand]
        public void ResetFiltres()
        {
            Filtre = string.Empty;
        }

        [RelayCommand]
        public async Task Actualiser()
        {
            await LoadFamillesArticlesAsync();
            ApplyFilters();
        }


        [RelayCommand]
        public void ModifierFamilleArticle()
        {
            if (FamilleCourante == null)
            {
                return;
            }

            _mainViewModel.AfficherFamillesArticlesDetails(FamilleCourante);
        }

        [RelayCommand]
        public async Task SupprimerFamilleArticle()
        {
            if (FamilleCourante == null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'article '{FamilleCourante.Libelle}' ?",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            await HttpClientService.Instance.DeleteFamilleArticle(FamilleCourante.Id);

            FamillesArticles.Remove(FamilleCourante);
            ApplyFilters();

        }

        [RelayCommand]
        public void NouveauFamilleArticle()
        {
            var emptyFamilleArticle = new FamilleArticleDto();
            _mainViewModel.AfficherFamillesArticlesDetails(emptyFamilleArticle);
        }
    }
}
