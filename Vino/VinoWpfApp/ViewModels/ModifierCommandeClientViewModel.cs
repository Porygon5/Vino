using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.ViewModels
{
    partial class ModifierCommandeClientViewModel : ViewModelBase
    {
        private readonly CommandeClientDto _commandeOriginale;

        public ObservableCollection<LigneCommandeDto> LignesCommande { get; set; } = new();
        
        public List<ArticleDto>? Articles { get; private set; }

        public string Reference => _commandeOriginale.Reference;
        public string ClientComplet => _commandeOriginale.ClientComplet;
        public string DateFormatee => _commandeOriginale.DateFormatee;
        public string Statut => _commandeOriginale.Statut;

        private ArticleDto? articleSelectionne;
        public ArticleDto? ArticleSelectionne
        {
            get => articleSelectionne;
            set
            {
                articleSelectionne = value;
                NotifyPropertyChanged(nameof(ArticleSelectionne));
            }
        }

        private int quantite = 1;
        public int Quantite
        {
            get => quantite;
            set
            {
                quantite = value;
                NotifyPropertyChanged(nameof(Quantite));
            }
        }

        public decimal MontantTotal => LignesCommande.Sum(l => l.SousTotal);

        public ModifierCommandeClientViewModel(CommandeClientDto commande)
        {
            _commandeOriginale = commande;
            InitializeData();
            _ = LoadArticles();
        }

        private void InitializeData()
        {
            foreach (var detail in _commandeOriginale.Details)
            {
                LignesCommande.Add(new LigneCommandeDto
                {
                    ArticleId = detail.ArticleId,
                    ArticleReference = detail.ArticleReference,
                    ArticleLibelle = detail.ArticleLibelle,
                    PrixUnitaire = detail.PrixUnitaire,
                    Quantite = detail.Quantite
                });
            }
            NotifyPropertyChanged(nameof(MontantTotal));
        }

        private async Task LoadArticles()
        {
            try
            {
                var articles = await HttpClientService.Instance.GetArticles();
                Articles = articles;
                NotifyPropertyChanged(nameof(Articles));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des articles : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void AjouterLigne()
        {
            if (ArticleSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un article", "Attention", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Quantite <= 0)
            {
                MessageBox.Show("La quantité doit être supérieure à 0", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier le stock (optionnel mais recommandé)
            if (ArticleSelectionne.QuantiteActuelle < Quantite)
            {
                MessageBox.Show($"Stock insuffisant. Stock actuel : {ArticleSelectionne.QuantiteActuelle}", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier si l'article n'est pas déjà dans la liste
            var ligneExistante = LignesCommande.FirstOrDefault(l => l.ArticleId == ArticleSelectionne.Id);
            if (ligneExistante != null)
            {
                if (ArticleSelectionne.QuantiteActuelle < ligneExistante.Quantite + Quantite)
                {
                    MessageBox.Show($"Stock insuffisant pour l'ajout. Stock actuel : {ArticleSelectionne.QuantiteActuelle}", "Attention",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                ligneExistante.Quantite += Quantite;
            }
            else
            {
                LignesCommande.Add(new LigneCommandeDto
                {
                    ArticleId = ArticleSelectionne.Id,
                    ArticleReference = ArticleSelectionne.Reference,
                    ArticleLibelle = ArticleSelectionne.Libelle,
                    PrixUnitaire = ArticleSelectionne.PrixUnitaireClient,
                    Quantite = Quantite
                });
            }

            // Réinitialiser
            ArticleSelectionne = null;
            Quantite = 1;
            
            NotifyPropertyChanged(nameof(MontantTotal));
        }

        [RelayCommand]
        private void SupprimerLigne(LigneCommandeDto? ligne)
        {
            if (ligne != null)
            {
                LignesCommande.Remove(ligne);
                NotifyPropertyChanged(nameof(MontantTotal));
            }
        }

        public async Task<bool> Valider()
        {
            if (!LignesCommande.Any())
            {
                MessageBox.Show("Veuillez ajouter au moins un article", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                // Mettre à jour l'objet commande original avec les nouvelles lignes
                _commandeOriginale.Details = LignesCommande.Select(l => new CommandeDetailDto
                {
                    ArticleId = l.ArticleId,
                    ArticleReference = l.ArticleReference,
                    ArticleLibelle = l.ArticleLibelle,
                    Quantite = l.Quantite,
                    PrixUnitaire = l.PrixUnitaire
                }).ToList();
                
                // Recalculer le montant total (si nécessaire, ou laisser le backend le faire)
                _commandeOriginale.MontantTotal = _commandeOriginale.Details.Sum(d => d.SousTotal);

                await HttpClientService.Instance.PutCommandeClient(_commandeOriginale.Id, _commandeOriginale);
                
                MessageBox.Show("Commande modifiée avec succès !", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification de la commande : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}
