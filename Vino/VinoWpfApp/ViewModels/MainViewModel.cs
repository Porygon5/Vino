using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using VinoModel.Entities;
using VinoTransverse.Dto;
using VinoWpfApp.Views;

namespace VinoWpfApp.ViewModels
{
    partial class MainViewModel : ViewModelBase
    {
        #region singleton
        private MainViewModel() { }

        private static MainViewModel? instance;

        public static MainViewModel Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new MainViewModel();
                }
                return instance;
            }
        }

        #endregion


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
            var viewModel = new ArticlesViewModel();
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
            var viewModel = new ArticlesDetailsViewModel(article);
            ControlAffiche = new UcArticlesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFamillesArticles()
        {
            this.Titre = "Familles d'articles";
            var viewModel = new FamillesArticlesViewModel();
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
            var viewModel = new FamillesArticlesDetailsViewModel(familleArticle);
            ControlAffiche = new UcFamillesArticlesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherInventaires()
        {
            this.Titre = "Inventaires";
            var viewModel = new InventairesViewModel();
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
            var viewModel = new InventairesDetailsViewModel(inventaire);
            ControlAffiche = new UcInventairesDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherFournisseurs()
        {
            this.Titre = "Fournisseurs";
            var viewModel = new FournisseursViewModel();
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
            var viewModel = new FournisseursDetailsViewModel(fournisseur);
            ControlAffiche = new UcFournisseursDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherCommandesFournisseur()
        {
            this.Titre = "Commandes Fournisseur";
            ControlAffiche = new UcCommandesFournisseur();
            ControlAffiche.DataContext = new CommandesFournisseurViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherCommandesClient()
        {
            this.Titre = "Commandes Client";
            ControlAffiche = new UcCommandesClient();
            ControlAffiche.DataContext = new CommandesClientViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        internal void AfficherCommandeClientDetails(CommandeClientDto commande)
        {
            if (commande.Id == 0)
            {
                this.Titre = "Nouvelle commande client";
            }
            else
            {
                this.Titre = $"Détails de la commande - {commande.Reference}";
            }

            var viewModel = new CommandesClientDetailsViewModel(commande);
            ControlAffiche = new UcCommandesClientDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        internal void AfficherCommandeFournisseurDetails(CommandeFournisseurDto commande)
        {
            if (commande.Id == 0)
            {
                this.Titre = "Nouvelle commande fournisseur";
            }
            else
            {
                this.Titre = $"Détails de la commande - {commande.Reference}";
            }

            var viewModel = new CommandesFournisseurDetailsViewModel(commande);
            ControlAffiche = new UcCommandesFournisseurDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherClients()
        {
            this.Titre = "Clients";
            ControlAffiche = new UcClients();
            ControlAffiche.DataContext = new ClientsViewModel();
            NotifyPropertyChanged(nameof(ControlAffiche));
        }

        [RelayCommand]
        public void AfficherClientDetails(ClientDto client)
        {
            if (client == null)
            {
                return;
            }
            this.Titre = $"Détails du client - {client.Nom}";
            var viewModel = new ClientsDetailsViewModel(client);
            ControlAffiche = new UcClientsDetails();
            ControlAffiche.DataContext = viewModel;
            NotifyPropertyChanged(nameof(ControlAffiche));
        }
    }
}
