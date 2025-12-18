using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class FournisseursDetailsViewModel : ViewModelBase
    {
        public FournisseursDetailsViewModel(FournisseurDto fournisseur)
        {
            FournisseurCourant = fournisseur ?? new FournisseurDto();
        }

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

            MainViewModel.Instance.AfficherFournisseurs();
        }

        [RelayCommand]
        public void Annuler()
        {
            MainViewModel.Instance.AfficherFournisseurs();
        }
    }
}
