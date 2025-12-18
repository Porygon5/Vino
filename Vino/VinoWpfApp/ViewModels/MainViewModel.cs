using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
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
        public void AfficherArticles()
        {
            this.Titre = "Articles";
            var viewModel = new ArticlesViewModel(this);
            ControlAffiche = new UcArticles();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherArticleDetails(ArticleDto article)
        {
            if (article == null)
            {
                return;
            }
            this.Titre = $"Détails de l'article - {article.Libelle}";
            var viewModel = new ArticlesDetailsViewModel(this, article);
            ControlAffiche = new UcArticlesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFamillesArticles()
        {
            this.Titre = "Familles d'articles";
            var viewModel = new FamillesArticlesViewModel(this);
            ControlAffiche = new UcFamillesArticles();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFamillesArticlesDetails(FamilleArticleDto familleArticle)
        {
            if (familleArticle == null)
            {
                return;
            }
            this.Titre = $"Détails de la famille d'article - {familleArticle.Libelle}";
            var viewModel = new FamillesArticlesDetailsViewModel(this, familleArticle);
            ControlAffiche = new UcFamillesArticlesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherInventaires()
        {
            this.Titre = "Inventaires";
            var viewModel = new InventairesViewModel(this);
            ControlAffiche = new UcInventaires();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherInventaireDetails(InventaireDto inventaire)
        {
            if (inventaire == null)
            {
                return;
            }
            this.Titre = $"Détails de l'inventaire - {inventaire.Date.ToShortDateString()}";
            var viewModel = new InventairesDetailsViewModel(this, inventaire);
            ControlAffiche = new UcInventairesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFournisseurs()
        {
            this.Titre = "Fournisseurs";
            var viewModel = new FournisseursViewModel(this);
            ControlAffiche = new UcFournisseurs();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFournisseursDetails(FournisseurDto fournisseur)
        {
            if (fournisseur == null)
            {
                return;
            }
            this.Titre = $"Détails du fournisseur - {fournisseur.Nom}";
            var viewModel = new FournisseursDetailsViewModel(this, fournisseur);
            ControlAffiche = new UcFournisseursDetails();
            ControlAffiche.DataContext = viewModel;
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
