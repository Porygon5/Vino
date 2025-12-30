using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;
using VinoWpfApp.Views;

namespace VinoWpfApp.ViewModels
{
    partial class CommandesClientDetailsViewModel : ViewModelBase
    {
        // ========== CONSTRUCTEUR ==========
        public CommandesClientDetailsViewModel(CommandeClientDto commande)
        {
            Commande = commande ?? new CommandeClientDto();

            // écouter les changements dans Details
            Commande.Details.CollectionChanged += (s, e) =>
            {
                NotifyPropertyChanged(nameof(MontantTotal));
                NotifyPropertyChanged(nameof(HasNoArticles));
            };

            _ = LoadData();
        }

        // ========== PROPRIÉTÉS ==========

        private CommandeClientDto commande = null!;
        public CommandeClientDto Commande
        {
            get { return commande; }
            set
            {
                if (commande != value)
                {
                    commande = value;
                    NotifyPropertyChanged(nameof(Commande));
                    NotifyPropertyChanged(nameof(MontantTotal));
                    NotifyPropertyChanged(nameof(HasNoArticles));
                }
            }
        }

        // Liste de tous les clients disponibles
        public List<ClientDto>? Clients { get; private set; }

        // Client actuellement sélectionné
        private ClientDto? clientCourant;
        public ClientDto? ClientCourant
        {
            get => clientCourant;
            set
            {
                if (clientCourant != value)
                {
                    clientCourant = value;
                    if (clientCourant != null && Commande != null)
                    {
                        Commande.ClientId = clientCourant.Id;
                        Commande.ClientNom = clientCourant.Nom;
                        Commande.ClientPrenom = clientCourant.Prenom;
                    }
                    NotifyPropertyChanged(nameof(ClientCourant));
                }
            }
        }

        // Liste de tous les articles disponibles (pour l'ajout)
        public List<ArticleDto>? Articles { get; private set; }

        // Montant total de la commande (calculé)
        public decimal MontantTotal
        {
            get
            {
                if (Commande?.Details == null)
                    return 0;

                return Commande.Details.Sum(d => d.Quantite * d.PrixUnitaire);
            }
        }

        // Pour afficher le message "Aucun article"
        public bool HasNoArticles
        {
            get => Commande?.Details == null || Commande.Details.Count == 0;
        }

        // ========== CHARGEMENT DES DONNÉES ==========

        private async Task LoadData()
        {
            try
            {
                // Charger les clients
                Clients = await HttpClientService.Instance.GetClients();
                NotifyPropertyChanged(nameof(Clients));

                // Sélectionner le client de la commande
                if (Commande.ClientId > 0 && Clients != null)
                {
                    ClientCourant = Clients.FirstOrDefault(c => c.Id == Commande.ClientId);
                }

                // Charger les articles
                Articles = await HttpClientService.Instance.GetArticles();
                NotifyPropertyChanged(nameof(Articles));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========== COMMANDES ==========

        // Enregistrer la commande
        [RelayCommand]
        private async Task Enregistrer()
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(Commande.Reference))
                {
                    MessageBox.Show("La référence est obligatoire.",
                        "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (ClientCourant == null)
                {
                    MessageBox.Show("Veuillez sélectionner un client.",
                        "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (Commande.Details == null || Commande.Details.Count == 0)
                {
                    MessageBox.Show("Veuillez ajouter au moins un article à la commande.",
                        "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Mettre à jour le ClientId
                Commande.ClientId = ClientCourant.Id;

                // Sauvegarder
                if (Commande.Id == 0)
                {
                    // Nouvelle commande
                    await HttpClientService.Instance.PostCommandeClient(Commande);
                }
                else
                {
                    // Modification de commande existante
                    await HttpClientService.Instance.PutCommandeClient(Commande.Id, Commande);
                    MessageBox.Show("Commande modifiée avec succès !",
                        "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Retour à la liste
                MainViewModel.Instance.AfficherCommandesClient();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Annuler et retourner à la liste
        [RelayCommand]
        private void Annuler()
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment annuler les modifications ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainViewModel.Instance.AfficherCommandesClient();
            }
        }

        // Ajouter un article à la commande
        [RelayCommand]
        private void AjouterArticle()
        {
            if (Articles == null || Articles.Count == 0)
            {
                MessageBox.Show("Aucun article disponible.",
                    "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Ouvrir la dialog de sélection
            var dialog = new UcAjouterArticleCommandeDialog(Articles);
            if (dialog.ShowDialog() == true)
            {
                var viewModel = (AjouterArticleCommandeViewModel)dialog.DataContext;

                if (viewModel.ArticleSelectionne != null)
                {
                    var article = viewModel.ArticleSelectionne;

                    // Vérifier si l'article n'est pas déjà dans la commande
                    var existant = Commande.Details.FirstOrDefault(d => d.ArticleId == article.Id);
                    if (existant != null)
                    {
                        MessageBox.Show("Cet article est déjà dans la commande. Modifiez la quantité si nécessaire.",
                            "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    // Ajouter l'article
                    var nouveauDetail = new CommandeDetailDto
                    {
                        ArticleId = article.Id,
                        ArticleReference = article.Reference,
                        ArticleLibelle = article.Libelle,
                        Quantite = viewModel.QuantiteSelectionnee,
                        PrixUnitaire = article.PrixUnitaireClient
                    };

                    Commande.Details.Add(nouveauDetail);

                    // Notifier les changements
                    NotifyPropertyChanged(nameof(Commande.Details));
                    NotifyPropertyChanged(nameof(MontantTotal));
                    NotifyPropertyChanged(nameof(HasNoArticles));
                }
            }
        }

        // Supprimer un article de la commande
        [RelayCommand]
        private void SupprimerArticle(CommandeDetailDto? detail)
        {
            if (detail == null) return;

            var result = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'article '{detail.ArticleLibelle}' de la commande ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Commande.Details.Remove(detail);

                // Notifier les changements
                NotifyPropertyChanged(nameof(Commande));
                NotifyPropertyChanged(nameof(MontantTotal));
                NotifyPropertyChanged(nameof(HasNoArticles));
            }
        }
    }
}