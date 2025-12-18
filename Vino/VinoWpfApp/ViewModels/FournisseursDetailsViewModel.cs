using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class FournisseursDetailsViewModel : ViewModelBase
    {
        public FournisseursDetailsViewModel(MainViewModel mainViewModel,FournisseurDto fournisseur)
        {
            _mainViewModel = mainViewModel;
            FournisseurCourant = fournisseur ?? new FournisseurDto();
        }

        private readonly MainViewModel _mainViewModel;

        public FournisseurDto FournisseurCourant { get; set; }

        [RelayCommand]
        public async Task Enregistrer()
        {
            try
            {
                if (FournisseurCourant.Id == 0)
                {
                    // Créer un nouveau fournisseur
                    await HttpClientService.Instance.CreateFournisseur(FournisseurCourant);
                }
                else
                {
                    // Modifier le fournisseur 
                    await HttpClientService.Instance.UpdateFournisseur(FournisseurCourant);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'enregistrement: {ex.Message}");
            }

            _mainViewModel.AfficherFournisseurs();
        }

        [RelayCommand]
        public void Annuler()
        {
            _mainViewModel.AfficherFournisseurs();
        }
    }
}
