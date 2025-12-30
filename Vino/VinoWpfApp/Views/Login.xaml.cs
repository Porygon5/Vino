using System.Windows;
using VinoWpfApp.ViewModels;

namespace VinoWpfApp.Views
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            // Définir le DataContext avec le ViewModel
            this.DataContext = new LoginViewModel();
        }
    }
}
