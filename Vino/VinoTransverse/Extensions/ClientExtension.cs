using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class ClientExtension
    {
        public static ClientDto ToDto(this Client c)
        {
            if (c == null) return null!;
            
            return new ClientDto
            {
                Id = c.Id,
                Nom = c.Nom,
                Prenom = c.Prenom,
                Email = c.Email,
                Telephone = c.Telephone,
                Adresse = c.Adresse,
                CodePostal = c.CodePostal,
                Ville = c.Ville
            };
        }

        public static Client FromDto(this ClientDto dto)
        {
            if (dto == null) return null!;

            return new Client
            {
                Id = dto.Id,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Email = dto.Email,
                Telephone = dto.Telephone,
                Adresse = dto.Adresse,
                CodePostal = dto.CodePostal,
                Ville = dto.Ville
            };
        }

        public static void UpdateFromDto(this Client entity, ClientDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Nom = dto.Nom;
            entity.Prenom = dto.Prenom;
            entity.Email = dto.Email;
            entity.Telephone = dto.Telephone;
            entity.Adresse = dto.Adresse;
            entity.CodePostal = dto.CodePostal;
            entity.Ville = dto.Ville;
        }
    }
}
