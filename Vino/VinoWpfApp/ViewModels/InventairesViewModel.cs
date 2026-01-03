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
    partial class InventairesViewModel : ViewModelBase
    {
        public InventairesViewModel()
        {
            _ = LoadInventairesAsync();
        }


        public ObservableCollection<InventaireDto> Inventaires { get; set; } = null!;

        //observer permet de trier/filtrer, savoir quel objet est sélectionné
        public ICollectionView Observer { get; set; } = null!;

        //article sélectionné
        public InventaireDto? InventaireCourant
        {
            get => Observer?.CurrentItem == null ? null : (InventaireDto?)Observer?.CurrentItem!;
        }

        private async Task LoadInventairesAsync()
        {
            var inventaires = await HttpClientService.Instance.GetInventaires();
            Inventaires = new ObservableCollection<InventaireDto>(inventaires);
            Observer = CollectionViewSource.GetDefaultView(Inventaires);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(InventaireCourant));
            };
            NotifyPropertyChanged(nameof(Inventaires));

            Observer.MoveCurrentTo(null);
        }

        #region Filtres
        // filtre les inventaires sur date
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


        //appliquer les filtres
        private void ApplyFilters()
        {
            Observer.Filter = AllFilters;
            Observer.Refresh();
        }

        //vérifier tous les filtres
        private bool AllFilters(object obj)
        {
            if (obj is not InventaireDto inventaire)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtre))
            {
                if (!inventaire.Date.ToString("dd/MM/yyyy").Contains(filtre, StringComparison.InvariantCultureIgnoreCase))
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

        #endregion

        [RelayCommand]
        public async Task Actualiser()
        {
            await LoadInventairesAsync();
            ApplyFilters();
            NotificationService.Instance.Success("Inventaires actualisés");
        }

        [RelayCommand]
        public void ModifierInventaire()
        {
            if (InventaireCourant == null)
            {
                return;
            }

            MainViewModel.Instance.AfficherInventaireDetails(InventaireCourant);
        }

        [RelayCommand]
        public void NouveauInventaire()
        {
            var emptyInventaire = new InventaireDto();
            emptyInventaire.Date = DateTime.Now;
            MainViewModel.Instance.AfficherInventaireDetails(emptyInventaire);
        }

        [RelayCommand]
        public async Task SupprimerInventaire()
        {
            if (InventaireCourant == null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'inventaire n°'{InventaireCourant.Id}' ?",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                await HttpClientService.Instance.DeleteInventaire(InventaireCourant.Id);
                Inventaires.Remove(InventaireCourant);
                ApplyFilters();
                NotificationService.Instance.Success("Inventaire supprimé");
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
            }
        }
    }
}
