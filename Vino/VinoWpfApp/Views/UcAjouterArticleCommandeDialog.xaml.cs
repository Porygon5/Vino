using System.Collections.Generic;
using System.Windows;
using VinoTransverse.Dto;
using VinoWpfApp.ViewModels;

namespace VinoWpfApp.Views
{
    public partial class UcAjouterArticleCommandeDialog : Window
    {
        public UcAjouterArticleCommandeDialog(List<ArticleDto> articles)
        {
            InitializeComponent();
            DataContext = new AjouterArticleCommandeViewModel(this, articles);
        }
    }
}