using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class CommandeFournisseurExtension
    {
        public static CommandeFournisseurDto ToDto(this CommandeFournisseur commande)
        {
            if (commande == null) return null!;

            return new CommandeFournisseurDto
            {
                Id = commande.Id,
                Reference = commande.Reference,
                DateCommande = commande.DateCommande,
                Statut = commande.Statut,
                FournisseurId = commande.FournisseurId,
                FournisseurNom = commande.Fournisseur?.Nom ?? string.Empty,
                Details = commande.CommandeFournisseurDetails?.Select(d => d.ToDto()).ToList() ?? new List<CommandeDetailDto>()
            };
        }

        public static CommandeFournisseur FromDto(this CommandeFournisseurDto dto)
        {
            if (dto == null) return null!;

            return new CommandeFournisseur
            {
                Id = dto.Id,
                Reference = dto.Reference,
                DateCommande = dto.DateCommande,
                Statut = dto.Statut,
                FournisseurId = dto.FournisseurId,
                CommandeFournisseurDetails = dto.Details.Select(d => d.FromDtoToCommandeFournisseur()).ToList()
            };
        }

        public static void UpdateFromDto(this CommandeFournisseur entity, CommandeFournisseurDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Reference = dto.Reference;
            entity.DateCommande = dto.DateCommande;
            entity.Statut = dto.Statut;
            entity.FournisseurId = dto.FournisseurId;
        }
    }
}
