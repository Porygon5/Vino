using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class InventairesDetailsViewModel : ViewModelBase
    {
        public InventairesDetailsViewModel(MainViewModel mainViewModel,InventaireDto inventaire)
        {
            _mainViewModel = mainViewModel;
            InventaireCourant = inventaire ?? new InventaireDto();

            if (InventaireCourant.Id == 0 || InventaireCourant.InventaireDetails == null || !InventaireCourant.InventaireDetails.Any())
            {
                _ = InitialiserDetailsAsync();
            }
        }

        public InventaireDto InventaireCourant { get; set; } = null!;

        private readonly MainViewModel _mainViewModel;
        
        private async Task InitialiserDetailsAsync()
        {
            var articles = await HttpClientService.Instance.GetArticles();

            InventaireCourant.InventaireDetails = articles.Select(article => new InventaireDetailDto
            {
                Article = article,
                QuantiteAvant = article.QuantiteActuelle,
                QuantiteApres = article.QuantiteActuelle
            }).ToList();

            NotifyPropertyChanged(nameof(InventaireCourant));
        }

        [RelayCommand]
        public async Task Enregistrer()
        {
            try
            {
                if (InventaireCourant.Id == 0)
                {
                    await HttpClientService.Instance.CreateInventaire(InventaireCourant);
                }
                else
                {
                    await HttpClientService.Instance.UpdateInventaire(InventaireCourant);
                }
            }
            catch (Exception ex)
            {
                // Gérer l'erreur
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
            }

            _mainViewModel.AfficherInventaires();
        }

        [RelayCommand]
        public void Annuler()
        {
            _mainViewModel.AfficherInventaires();
        }
    }
}
