using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class InventaireExtension
    {
        public static InventaireDto ToDto(this Inventaire inventaire)
        {
            if (inventaire == null) return null!;

            return new InventaireDto
            {
                Id = inventaire.Id,
                Date = inventaire.Date,
                EstClos = inventaire.EstClos,
                InventaireDetails = inventaire.InventaireDetails?.Select(d => d.ToDto()).ToList()
            };
        }

        public static Inventaire FromDto(this InventaireDto inventaireDto)
        {
            if (inventaireDto == null) return null!;
            return new Inventaire
            {
                Id = inventaireDto.Id,
                Date = inventaireDto.Date.Kind == DateTimeKind.Unspecified 
                    ? DateTime.SpecifyKind(inventaireDto.Date, DateTimeKind.Utc)
                    : inventaireDto.Date.ToUniversalTime(),
                EstClos = inventaireDto.EstClos,
                InventaireDetails = inventaireDto.InventaireDetails?.Select(d => d.FromDto()).ToList()
            };
        }

        public static void UpdateFromDto(this Inventaire entity, InventaireDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Date = dto.Date.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc)
                : dto.Date.ToUniversalTime();
            entity.EstClos = dto.EstClos;
        }
    }
}
