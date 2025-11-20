using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpf;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class LoginViewModel : ViewModelBase
    {
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; NotifyPropertyChanged(); }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; NotifyPropertyChanged(); }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set 
            { 
                _errorMessage = value; 
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(HasError)); // Notifier aussi HasError
            }
        }

        // Propriété calculée pour la visibilité
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        [RelayCommand]
        private void Close()
        {
            Application.Current.Shutdown();
        }

        [RelayCommand]
        private async Task Login(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            var password = passwordBox?.Password;

            // Vérification basique
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Veuillez saisir l'email et le mot de passe.";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var loginDto = new LoginRequestDto
                {
                    Email = Email,
                    MotDePasse = password // On envoie le mot de passe en clair, c'est l'API qui vérifiera le hash
                };

                // Appel API réel via le Service
                var result = await HttpClientService.Instance.LoginAsync(loginDto);

                // Vérifier que l'utilisateur est admin
                if (!result.EstAdmin)
                {
                    ErrorMessage = "Accès refusé : Seuls les administrateurs peuvent accéder à cette application.";
                    return;
                }

                // Stocker les infos en session
                Session.Token = result.Token;
                Session.UserInfo = result;

                // Ouvrir le Menu Principal
                var menuPrincipal = new MenuPrincipal();
                menuPrincipal.Show();

                // Fermer proprement la fenêtre de login
                foreach (Window window in Application.Current.Windows)
                {
                    if (window.GetType().Name == "Login")
                    {
                        window.Close();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Affiche le message d'erreur renvoyé par l'API
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
