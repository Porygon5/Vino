using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class CommandeDetailExtension
    {
        public static CommandeDetailDto ToDto(this CommandeClientDetail detail)
        {
            if (detail == null) return null!;

            return new CommandeDetailDto
            {
                Id = detail.Id,
                ArticleId = detail.ArticleId,
                ArticleReference = detail.Article?.Reference ?? string.Empty,
                ArticleLibelle = detail.Article?.Libelle ?? string.Empty,
                ArticleImageUrl = detail.Article?.ImageUrl,
                Quantite = detail.Quantite,
                PrixUnitaire = detail.Article?.PrixUnitaireClient ?? 0
            };
        }

        public static CommandeDetailDto ToDto(this CommandeFournisseurDetail detail)
        {
            if (detail == null) return null!;

            return new CommandeDetailDto
            {
                Id = detail.Id,
                ArticleId = detail.ArticleId,
                ArticleReference = detail.Article?.Reference ?? string.Empty,
                ArticleLibelle = detail.Article?.Libelle ?? string.Empty,
                ArticleImageUrl = detail.Article?.ImageUrl,
                Quantite = detail.Quantite,
                PrixUnitaire = detail.Article?.PrixUnitaireFournisseur ?? 0
            };
        }

        public static CommandeClientDetail FromDtoToCommandeClient(this CommandeDetailDto dto)
        {
            if (dto == null) return null!;

            return new CommandeClientDetail
            {
                Id = dto.Id,
                ArticleId = dto.ArticleId,
                Quantite = dto.Quantite
            };
        }

        public static CommandeFournisseurDetail FromDtoToCommandeFournisseur(this CommandeDetailDto dto)
        {
            if (dto == null) return null!;

            return new CommandeFournisseurDetail
            {
                Id = dto.Id,
                ArticleId = dto.ArticleId,
                Quantite = dto.Quantite
            };
        }

        public static void UpdateFromDto(this CommandeClientDetail entity, CommandeDetailDto dto)
        {
            if (entity == null || dto == null) return;

            entity.ArticleId = dto.ArticleId;
            entity.Quantite = dto.Quantite;
        }

        public static void UpdateFromDto(this CommandeFournisseurDetail entity, CommandeDetailDto dto)
        {
            if (entity == null || dto == null) return;

            entity.ArticleId = dto.ArticleId;
            entity.Quantite = dto.Quantite;
        }
    }
}
