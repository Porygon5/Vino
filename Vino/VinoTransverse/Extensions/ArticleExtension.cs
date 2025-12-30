using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class ArticleExtension
    {
        public static ArticleDto ToDto(this Article a)
        {
            if (a == null) return null!;
            return new ArticleDto
            {
                Id = a.Id,
                Reference = a.Reference,
                Description = a.Description,
                Libelle = a.Libelle,
                PrixUnitaireClient = a.PrixUnitaireClient,
                PrixGroupeClient = a.PrixGroupeClient,
                PrixUnitaireFournisseur = a.PrixUnitaireFournisseur,
                Annee = a.Annee,
                Maison = a.Maison,
                Volume = a.Volume,
                DegreAlcool = a.DegreAlcool,
                DateCreation = a.DateCreation,
                QuantiteActuelle = a.QuantiteActuelle,
                QuantiteReservee = a.QuantiteReservee,
                SeuilMinimum = a.SeuilMinimum,
                ReaproAuto = a.ReaproAuto,
                Fournisseur = a.Fournisseur?.ToDto(),
                FamilleArticle = a.FamilleArticle?.ToDto()
            };
        }

        public static Article FromDto(this ArticleDto a)
        {
            if (a == null) return null!;

            return new Article
            {
                Id = a.Id,
                Reference = a.Reference,
                Description = a.Description,
                Libelle = a.Libelle,
                PrixUnitaireClient = a.PrixUnitaireClient,
                PrixGroupeClient = a.PrixGroupeClient,
                PrixUnitaireFournisseur = a.PrixUnitaireFournisseur,
                Annee = a.Annee,
                Maison = a.Maison,
                Volume = a.Volume,
                DegreAlcool = a.DegreAlcool,
                DateCreation = a.DateCreation,
                QuantiteActuelle = a.QuantiteActuelle,
                QuantiteReservee = a.QuantiteReservee,
                SeuilMinimum = a.SeuilMinimum,
                ReaproAuto = a.ReaproAuto,
                FournisseurId = a.Fournisseur != null ? a.Fournisseur.Id : 0,
                FamilleArticleId = a.FamilleArticle != null ? a.FamilleArticle.Id : 0
            };
        }
    }
}
