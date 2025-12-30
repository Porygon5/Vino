using System.Windows;
using System.Windows.Input;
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

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }
    }
}
