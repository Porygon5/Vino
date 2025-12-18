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
                QuantiteAvant = inventaireDetailDto.QuantiteAvant,
                QuantiteApres = inventaireDetailDto.QuantiteApres
            };
        }
    }
}
