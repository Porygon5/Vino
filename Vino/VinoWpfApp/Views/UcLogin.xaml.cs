using System.Windows;
using VinoWpfApp.ViewModels;

namespace VinoWpfApp.Views
{
    /// <summary>
    /// Interaction logic for UcLogin.xaml
    /// </summary>
    public partial class UcLogin : Window
    {
        public UcLogin()
        {
            InitializeComponent();
            // Définir le DataContext avec le ViewModel
            this.DataContext = new LoginViewModel();
        }
    }
}
