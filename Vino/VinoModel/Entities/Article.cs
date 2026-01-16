using Microsoft.EntityFrameworkCore;

namespace VinoModel.Entities
{
    public class Article
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public decimal PrixUnitaireClient { get; set; }
        public decimal PrixGroupeClient { get; set; }
        public decimal PrixUnitaireFournisseur { get; set; }
        public int Annee { get; set; }
        public string Maison { get; set; } = string.Empty;
        public decimal Volume { get; set; }
        public decimal DegreAlcool { get; set; }
        public DateTime? DateCreation { get; set; }
        public int QuantiteActuelle { get; set; }
        public int QuantiteReservee { get; set; }
        public int SeuilMinimum { get; set; }
        public bool ReaproAuto { get; set; }
        public string? ImageUrl { get; set; }

        public int FournisseurId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Fournisseur? Fournisseur { get; set;}

        public int FamilleArticleId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public FamilleArticle? FamilleArticle { get; set; }

        public List<CommandeFournisseurDetail>? CommandeFournisseurDetails { get; set; }

        public List<CommandeClientDetail>? CommandesClientDetails { get; set; }

        public List<PanierDetail>? PanierDetails { get; set; }

        public List<InventaireDetail>? InventaireDetails { get; set; }
    }
}
