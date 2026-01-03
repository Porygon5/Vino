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
                    await HttpClientService.Instance.CreateFournisseur(FournisseurCourant);
                    NotificationService.Instance.Success($"Fournisseur '{FournisseurCourant.Nom}' créé");
                }
                else
                {
                    await HttpClientService.Instance.UpdateFournisseur(FournisseurCourant);
                    NotificationService.Instance.Success($"Fournisseur '{FournisseurCourant.Nom}' modifié");
                }
            }
            catch (Exception ex)
            {
                NotificationService.Instance.Error($"Erreur : {ex.Message}");
                return;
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
