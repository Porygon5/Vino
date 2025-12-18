using System.Windows;
using VinoTransverse.Dto;
using VinoWpfApp.ViewModels;

namespace VinoWpfApp.Views
{
    public partial class ModifierCommandeClientDialog : Window
    {
        private readonly ModifierCommandeClientViewModel _viewModel;

        public ModifierCommandeClientDialog(CommandeClientDto commande)
        {
            InitializeComponent();
            _viewModel = new ModifierCommandeClientViewModel(commande);
            this.DataContext = _viewModel;
        }

        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private async void BtnValider_Click(object sender, RoutedEventArgs e)
        {
            bool success = await _viewModel.Valider();
            if (success)
            {
                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
