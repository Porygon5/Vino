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
                ImageUrl = a.ImageUrl,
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
                ImageUrl = a.ImageUrl,
                FournisseurId = a.Fournisseur != null ? a.Fournisseur.Id : 0,
                FamilleArticleId = a.FamilleArticle != null ? a.FamilleArticle.Id : 0
            };
        }

        public static void UpdateFromDto(this Article entity, ArticleDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Reference = dto.Reference;
            entity.Description = dto.Description;
            entity.Libelle = dto.Libelle;
            entity.PrixUnitaireClient = dto.PrixUnitaireClient;
            entity.PrixGroupeClient = dto.PrixGroupeClient;
            entity.PrixUnitaireFournisseur = dto.PrixUnitaireFournisseur;
            entity.Annee = dto.Annee;
            entity.Maison = dto.Maison;
            entity.Volume = dto.Volume;
            entity.DegreAlcool = dto.DegreAlcool;
            entity.DateCreation = dto.DateCreation;
            entity.QuantiteActuelle = dto.QuantiteActuelle;
            entity.QuantiteReservee = dto.QuantiteReservee;
            entity.SeuilMinimum = dto.SeuilMinimum;
            entity.ReaproAuto = dto.ReaproAuto;
            entity.FournisseurId = dto.Fournisseur != null ? dto.Fournisseur.Id : entity.FournisseurId;
            entity.FamilleArticleId = dto.FamilleArticle != null ? dto.FamilleArticle.Id : entity.FamilleArticleId;
        }
    }
}
