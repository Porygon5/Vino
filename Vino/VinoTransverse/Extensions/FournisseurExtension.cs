using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class FournisseurExtension
    {
        public static FournisseurDto ToDto(this Fournisseur fournisseur)
        {
            if (fournisseur == null) return null!;
            return new FournisseurDto
            {
                Id = fournisseur.Id,
                Nom = fournisseur.Nom,
                Mail = fournisseur.Mail,
                Telephone = fournisseur.Telephone
            };
        }

        public static Fournisseur FromDto(this FournisseurDto fournisseurDto)
        {
            if (fournisseurDto == null) return null!;
            return new Fournisseur
            {
                Id = fournisseurDto.Id,
                Nom = fournisseurDto.Nom,
                Mail = fournisseurDto.Mail,
                Telephone = fournisseurDto.Telephone
            };
        }

        public static void UpdateFromDto(this Fournisseur entity, FournisseurDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Nom = dto.Nom;
            entity.Mail = dto.Mail;
            entity.Telephone = dto.Telephone;
        }
    }
}
