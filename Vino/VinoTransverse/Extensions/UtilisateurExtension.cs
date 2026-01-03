using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class UtilisateurExtension
    {
        public static UtilisateurDto ToDto(this Utilisateur utilisateur)
        {
            if (utilisateur == null) return null!;

            return new UtilisateurDto
            {
                Id = utilisateur.Id,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email,
                EstAdmin = utilisateur.EstAdmin
            };
        }

        public static Utilisateur FromDto(this UtilisateurDto dto)
        {
            if (dto == null) return null!;

            return new Utilisateur
            {
                Id = dto.Id,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Email = dto.Email,
                EstAdmin = dto.EstAdmin
            };
        }

        public static void UpdateFromDto(this Utilisateur entity, UtilisateurDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Nom = dto.Nom;
            entity.Prenom = dto.Prenom;
            entity.Email = dto.Email;
            entity.EstAdmin = dto.EstAdmin;
        }
    }
}
