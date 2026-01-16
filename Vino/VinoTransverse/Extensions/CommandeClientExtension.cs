using System.Collections.ObjectModel;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoTransverse.Extensions
{
    public static class CommandeClientExtension
    {
        public static CommandeClientDto ToDto(this CommandeClient commande)
        {
            if (commande == null) return null!;

            return new CommandeClientDto
            {
                Id = commande.Id,
                Reference = commande.Reference,
                Date = commande.Date,
                Statut = commande.Statut,
                ClientId = commande.ClientId,
                ClientNom = commande.Client?.Nom ?? string.Empty,
                ClientPrenom = commande.Client?.Prenom ?? string.Empty,
                AdresseLivraison = commande.AdresseLivraison,
                Details = new ObservableCollection<CommandeDetailDto>(
                    commande.CommandesClients?.Select(d => d.ToDto()).ToList() ?? new List<CommandeDetailDto>()
                )
            };
        }

        public static CommandeClient FromDto(this CommandeClientDto dto)
        {
            if (dto == null) return null!;

            return new CommandeClient
            {
                Id = dto.Id,
                Reference = dto.Reference,
                Date = dto.Date,
                Statut = dto.Statut,
                AdresseLivraison= dto.AdresseLivraison,
                ClientId = dto.ClientId,
                CommandesClients = dto.Details.Select(d => d.FromDtoToCommandeClient()).ToList()
            };
        }

        public static void UpdateFromDto(this CommandeClient entity, CommandeClientDto dto)
        {
            if (entity == null || dto == null) return;

            entity.Reference = dto.Reference;
            entity.Date = dto.Date;
            entity.Statut = dto.Statut;
            entity.ClientId = dto.ClientId;
            entity.AdresseLivraison = dto.AdresseLivraison;
        }
    }
}
