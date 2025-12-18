using System.Collections.Generic;
using System.Linq;
using System.Windows;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.Views
{
    public partial class DetailsCommandeClientDialog : Window
    {
        public CommandeClientDto Commande { get; set; }
        public List<CommandeDetailDto> Details { get; set; }
        public ClientDto? Client { get; set; }

        public DetailsCommandeClientDialog(CommandeClientDto commande, List<CommandeDetailDto> details)
        {
            InitializeComponent();

            Commande = commande;
            Details = details;

            // Récupérer les infos du client depuis le cache
            Client = HttpClientService.Instance.Clients?.FirstOrDefault(c => c.Id == commande.ClientId);

            DataContext = this;
        }

        private void BtnFermer_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DragMove();
        }
    }
}