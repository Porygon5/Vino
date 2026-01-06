using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class FamilleArticleExtension
    {
        public static FamilleArticleDto ToDto(this FamilleArticle familleArticle)
        {
            if (familleArticle == null) return null!;
            return new FamilleArticleDto
            {
                Id = familleArticle.Id,
                Libelle = familleArticle.Libelle
            };
        }

        public static FamilleArticle FromDto(this FamilleArticleDto familleArticleDto)
        {
            if (familleArticleDto == null) return null!;
            return new FamilleArticle
            {
                Id = familleArticleDto.Id,
                Libelle = familleArticleDto.Libelle
            };
        }

        public static void UpdateFromDto(this FamilleArticle entity, FamilleArticleDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Libelle = dto.Libelle;
        }
    }
}
