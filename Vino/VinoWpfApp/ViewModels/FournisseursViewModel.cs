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
    partial class FournisseursViewModel : ViewModelBase
    {
        public FournisseursViewModel()
        {
            _ = LoadFournisseursAsync();
        }


        public ObservableCollection<FournisseurDto> Fournisseurs { get; set; } = null!;

        //observer permet de trier/filtrer, savoir quel objet est sélectionné
        public ICollectionView Observer { get; set; } = null!;

        //article sélectionné
        public FournisseurDto? FournisseurCourant
        {
            get => Observer?.CurrentItem == null ? null : (FournisseurDto?)Observer?.CurrentItem!;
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
        private async Task LoadFournisseursAsync()
        {
            var fournisseurs = await HttpClientService.Instance.GetFournisseurs();
            Fournisseurs = new ObservableCollection<FournisseurDto>(fournisseurs);

            Observer = CollectionViewSource.GetDefaultView(Fournisseurs);

            Observer.CurrentChanged += (sender, e) =>
            {
                NotifyPropertyChanged(nameof(FournisseurCourant));
            };

            NotifyPropertyChanged(nameof(Fournisseurs));

            Observer.MoveCurrentTo(null);
        }


        private void ApplyFilters()
        {
            Observer.Filter = AllFilters;
            Observer.Refresh();
        }

        private bool AllFilters(object obj)
        {
            if (obj is not FournisseurDto fournisseur)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filtre))
            {

                if (!fournisseur.Nom.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !fournisseur.Telephone.Contains(filtre, StringComparison.InvariantCultureIgnoreCase)
                    && !fournisseur.Mail.Contains(filtre, StringComparison.InvariantCultureIgnoreCase))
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
            await LoadFournisseursAsync();
            ApplyFilters();
            NotificationService.Instance.Success("Liste des fournisseurs actualisée");
        }

        [RelayCommand]
        public void ModifierArticle()
        {
            if (FournisseurCourant == null)
            {
                return;
            }

            MainViewModel.Instance.AfficherFournisseursDetails(FournisseurCourant);
        }

        [RelayCommand]
        public async Task SupprimerFournisseur()
        {
            if (FournisseurCourant == null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer le fournisseur : '{FournisseurCourant.Nom}' ?",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var nom = FournisseurCourant.Nom;
                await HttpClientService.Instance.DeleteFournisseur(FournisseurCourant.Id);
                Fournisseurs.Remove(FournisseurCourant);
                ApplyFilters();
                NotificationService.Instance.Success($"Fournisseur '{nom}' supprimé");
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
            }
        }

        [RelayCommand]
        public void NouveauFournisseur()
        {
            var emptyFournisseur = new FournisseurDto();
            MainViewModel.Instance.AfficherFournisseursDetails(emptyFournisseur);
        }
    }
}

