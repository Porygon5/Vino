using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using VinoWpfApp.Views;

namespace VinoWpfApp.ViewModels
{
    partial class MainViewModel : ViewModelBase
    {
        public UserControl ControlAffiche { get; set; } = null!;

        private string titre = string.Empty;
        public string Titre
        {
            get
            {
                return titre;
            }
            set
            {
                if (titre != value)
                {
                    titre = value;
                    NotifyPropertyChanged(nameof(Titre));
                }
            }
        }

        [RelayCommand]
        private void AfficherArticles()
        {
            this.Titre = "Articles";
            ControlAffiche = new UcArticles();
            ControlAffiche.DataContext = new ArticlesViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        private void AfficherFamilles()
        {
            this.Titre = "Familles";
            ControlAffiche = new UcFamilles();
            ControlAffiche.DataContext = new FamillesViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        private void AfficherCommandesFournisseur()
        {
            this.Titre = "Commandes Fournisseur";
            ControlAffiche = new UcCommandesFournisseur();
            ControlAffiche.DataContext = new CommandesFournisseurViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        private void AfficherCommandesClient()
        {
            this.Titre = "Commandes Client";
            ControlAffiche = new UcCommandesClient();
            ControlAffiche.DataContext = new CommandesClientViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }
    }
}
