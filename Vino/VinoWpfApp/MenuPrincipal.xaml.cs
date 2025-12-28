using System.Windows;
using System.Windows.Controls;
using VinoWpfApp.Services;
using VinoWpfApp.ViewModels;
using VinoWpfApp.Views;

namespace VinoWpf
{
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();

            this.DataContext = MainViewModel.Instance;

            _ = HttpClientService.Instance.LoadParametres();

            txtUtilisateur.Text = "Admin";
            
            // Afficher les infos de l'utilisateur connecté depuis la Session
            if (Session.UserInfo != null)
            {
                txtUtilisateur.Text = $"{Session.UserInfo.Prenom} {Session.UserInfo.Nom}" + 
                                      (Session.UserInfo.EstAdmin ? " (Admin)" : " (Utilisateur)");
            }
            else
            {
                txtUtilisateur.Text = "Utilisateur non identifié";
            }
        }

        private void BtnInventaire_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter le module inventaire
            MessageBox.Show("Module Inventaire à venir", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCommandesFournisseur_Click(object sender, RoutedEventArgs e)
        {
            var mainViewModel = (MainViewModel)this.DataContext;
            mainViewModel.AfficherCommandesFournisseurCommand.Execute(null);
        }

        private void BtnCommandesClient_Click(object sender, RoutedEventArgs e)
        {
            var mainViewModel = (MainViewModel)this.DataContext;
            mainViewModel.AfficherCommandesClientCommand.Execute(null);
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter le module clients
            MessageBox.Show("Module Clients à venir", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnFournisseurs_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter le module fournisseurs
            MessageBox.Show("Module Fournisseurs à venir", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                // Nettoyer la session
                Session.Token = null;
                Session.UserInfo = null;
                
                // Déconnecter du HttpClient
                HttpClientService.Instance.Logout();
                
                // Retour à la fenêtre de connexion
                var loginWindow = new UcLogin();
                loginWindow.Show();
                
                this.Close();
            }
        }
    }
}