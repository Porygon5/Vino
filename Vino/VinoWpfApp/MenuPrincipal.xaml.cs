using System.Windows;
using System.Windows.Controls;
using VinoWpfApp.ViewModels;

namespace VinoWpf
{
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();

            //ne pas oublier de définir le DataContext avec l'instance de notre 1ère VM
            this.DataContext = new MainViewModel();

            LoadDashboard();
            txtUtilisateur.Text = "Admin";
        }

        private void LoadPage(UserControl page)
        {
            //ContentArea.Content = page;
        }

        private void LoadDashboard()
        {
            txtTitrePage.Text = "Tableau de bord";
            // LoadPage(new DashboardView());
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }

        private void BtnArticles_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Gestion des Articles";
            // LoadPage(new ArticlesView());
        }

        private void BtnFamilles_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Familles d'Articles";
            // LoadPage(new FamillesView());
        }

        private void BtnStock_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Gestion du Stock";
            // LoadPage(new StockView());
        }

        private void BtnInventaire_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Inventaire";
            // LoadPage(new InventaireView());
        }

        private void BtnCommandesFournisseur_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Commandes Fournisseur";
            // LoadPage(new CommandesFournisseurView());
        }

        private void BtnCommandesClient_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Commandes Client";
            // LoadPage(new CommandesClientView());
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Clients";
            // LoadPage(new ClientsView());
        }

        private void BtnFournisseurs_Click(object sender, RoutedEventArgs e)
        {
            txtTitrePage.Text = "Fournisseurs";
            // LoadPage(new FournisseursView());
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
                // Retour à la fenêtre de connexion si elle existe
                // var loginWindow = new LoginWindow();
                // loginWindow.Show();
                this.Close();
            }
        }
    }
}