using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class InventaireDetailExtension
    {
        public static InventaireDetailDto ToDto(this InventaireDetail inventaireDetail)
        {
            if (inventaireDetail == null) return null!;
            return new InventaireDetailDto
            {
                Id = inventaireDetail.Id,
                Article = inventaireDetail.Article?.ToDto(),
                QuantiteAvant = inventaireDetail.QuantiteAvant,
                QuantiteApres = inventaireDetail.QuantiteApres
            };
        }

        public static InventaireDetail FromDto(this InventaireDetailDto inventaireDetailDto)
        {
            if (inventaireDetailDto == null) return null!;
            return new InventaireDetail
            {
                Id = inventaireDetailDto.Id,
                Article = inventaireDetailDto.Article?.FromDto(),
                ArticleId = inventaireDetailDto.Article?.Id ?? 0,
                QuantiteAvant = inventaireDetailDto.QuantiteAvant,
                QuantiteApres = inventaireDetailDto.QuantiteApres
            };
        }

        public static void UpdateFromDto(this InventaireDetail entity, InventaireDetailDto dto)
        {
            if (entity == null || dto == null) return;

            entity.QuantiteAvant = dto.QuantiteAvant;
            entity.QuantiteApres = dto.QuantiteApres;
            entity.ArticleId = dto.Article?.Id ?? entity.ArticleId;
        }
    }
}
