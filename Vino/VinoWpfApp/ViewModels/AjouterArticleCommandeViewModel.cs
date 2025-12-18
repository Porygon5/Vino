using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using VinoTransverse.Dto;

namespace VinoWpfApp.ViewModels
{
    partial class AjouterArticleCommandeViewModel : ViewModelBase
    {
        private readonly Window _dialog;

        public ArticleDto? ArticleSelectionne { get; private set; }
        public int QuantiteSelectionnee { get; private set; }

        // Liste complète des articles
        private List<ArticleDto> _tousLesArticles;
        public ObservableCollection<ArticleDto> Articles { get; set; }
        public ICollectionView ArticlesView { get; set; }

        // Article sélectionné dans le DataGrid
        private ArticleDto? _articleCourant;
        public ArticleDto? ArticleCourant
        {
            get => _articleCourant;
            set
            {
                _articleCourant = value;
                NotifyPropertyChanged(nameof(ArticleCourant));
                NotifyPropertyChanged(nameof(PeutAjouter));
            }
        }

        // Texte de recherche
        private string _textRecherche = string.Empty;
        public string TextRecherche
        {
            get => _textRecherche;
            set
            {
                _textRecherche = value;
                NotifyPropertyChanged(nameof(TextRecherche));
                FiltrerArticles();
            }
        }

        // Quantité à ajouter
        private int _quantite = 1;
        public int Quantite
        {
            get => _quantite;
            set
            {
                if (value > 0)
                {
                    _quantite = value;
                    NotifyPropertyChanged(nameof(Quantite));
                }
            }
        }

        // Peut-on ajouter l'article ?
        public bool PeutAjouter => ArticleCourant != null;

        // Constructeur
        public AjouterArticleCommandeViewModel(Window dialog, List<ArticleDto> articles)
        {
            _dialog = dialog;
            _tousLesArticles = articles;
            Articles = new ObservableCollection<ArticleDto>(articles);
            ArticlesView = CollectionViewSource.GetDefaultView(Articles);
        }

        // Filtrer les articles
        private void FiltrerArticles()
        {
            if (string.IsNullOrWhiteSpace(TextRecherche))
            {
                ArticlesView.Filter = null;
            }
            else
            {
                var filtre = TextRecherche.ToLower();
                ArticlesView.Filter = obj =>
                {
                    if (obj is ArticleDto article)
                    {
                        return article.Reference.ToLower().Contains(filtre)
                            || article.Libelle.ToLower().Contains(filtre)
                            || article.Maison.ToLower().Contains(filtre);
                    }
                    return false;
                };
            }
            ArticlesView.Refresh();
        }

        // Commande : Ajouter
        [RelayCommand]
        private void Ajouter()
        {
            if (ArticleCourant == null)
            {
                MessageBox.Show("Veuillez sélectionner un article.",
                    "Aucun article sélectionné", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Valider la quantité
            if (Quantite <= 0)
            {
                MessageBox.Show("Veuillez entrer une quantité valide (nombre positif).",
                    "Quantité invalide", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier le stock
            if (Quantite > ArticleCourant.QuantiteActuelle)
            {
                var result = MessageBox.Show(
                    $"La quantité demandée ({Quantite}) dépasse le stock disponible ({ArticleCourant.QuantiteActuelle}).\n" +
                    "Voulez-vous continuer quand même ?",
                    "Stock insuffisant",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;
            }

            // Valider la sélection
            ArticleSelectionne = ArticleCourant;
            QuantiteSelectionnee = Quantite;
            _dialog.DialogResult = true;
            _dialog.Close();
        }

        // Commande : Annuler
        [RelayCommand]
        private void Annuler()
        {
            _dialog.DialogResult = false;
            _dialog.Close();
        }
    }
}