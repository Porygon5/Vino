using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class PanierDetailExtension
    {
        public static PanierDetailDto ToDto(this PanierDetail panierDetail)
        {
            if (panierDetail == null) return null!;

            return new PanierDetailDto
            {
                Id = panierDetail.Id,
                ClientId = panierDetail.ClientId,
                ArticleId = panierDetail.ArticleId,
                Quantite = panierDetail.Quantite,
                Article = panierDetail.Article?.ToDto()
            };
        }

        public static PanierDetail FromDto(this PanierDetailDto dto)
        {
            if (dto == null) return null!;

            return new PanierDetail
            {
                Id = dto.Id,
                ClientId = dto.ClientId,
                ArticleId = dto.ArticleId,
                Quantite = dto.Quantite
            };
        }

        public static void UpdateFromDto(this PanierDetail entity, PanierDetailDto dto)
        {
            if (entity == null || dto == null) return;

            entity.ClientId = dto.ClientId;
            entity.ArticleId = dto.ArticleId;
            entity.Quantite = dto.Quantite;
        }
    }
}
