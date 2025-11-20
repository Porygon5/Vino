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



        [RelayCommand]
        private void AfficherArticles()
        {
            ControlAffiche = new UcArticles();
            ControlAffiche.DataContext = new ArticlesViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }
    }
}
