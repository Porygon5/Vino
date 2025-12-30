using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinoModel.Context;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommandeClientsController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeClientsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeClients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeClientDto>>> GetCommandesClients()
        {
            var commandes = await _context.CommandesClients
                .Include(cc => cc.Client)
                .Include(cc => cc.CommandesClients!)
                .ThenInclude(d => d.Article)
                .ToListAsync();

            return commandes.Select(MapToDto).ToList();
        }

        private CommandeClientDto MapToDto(CommandeClient commande)
        {
            return new CommandeClientDto
            {
                Id = commande.Id,
                Reference = commande.Reference,
                Date = commande.Date,
                Statut = commande.Statut,
                ClientId = commande.ClientId,
                ClientNom = commande.Client?.Nom ?? string.Empty,
                ClientPrenom = commande.Client?.Prenom ?? string.Empty,
                //MontantTotal = commande.CommandesClients?.Sum(d => d.Quantite * d.Prix) ?? 0,
                Details = new ObservableCollection<CommandeDetailDto>(
                    commande.CommandesClients?.Select(d => new CommandeDetailDto
                    {
                        Id = d.Id,
                        ArticleId = d.ArticleId,
                        ArticleReference = d.Article?.Reference ?? string.Empty,
                        ArticleLibelle = d.Article?.Libelle ?? string.Empty,
                        Quantite = d.Quantite,
                        PrixUnitaire = d.Article?.PrixUnitaireClient ?? 0
                    }).ToList() ?? new List<CommandeDetailDto>()
                )
            };
        }

        // GET: api/CommandeClients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeClient>> GetCommandeClient(int id)
        {
            var commandeClient = await _context.CommandesClients.FindAsync(id);

            if (commandeClient == null)
            {
                return NotFound();
            }

            return commandeClient;
        }

        // PUT: api/CommandeClients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeClient(int id, CommandeClientDto commandeDto)
        {
            if (id != commandeDto.Id)
            {
                return BadRequest();
            }

            var existingCommande = await _context.CommandesClients
                .Include(cc => cc.CommandesClients)
                .FirstOrDefaultAsync(cc => cc.Id == id);

            if (existingCommande == null)
            {
                return NotFound();
            }

            // Mettre à jour les propriétés de base
            existingCommande.Reference = commandeDto.Reference;
            existingCommande.Date = commandeDto.Date;
            existingCommande.Statut = commandeDto.Statut;
            existingCommande.ClientId = commandeDto.ClientId;

            // Supprimer les anciennes lignes
            _context.CommandeClientDetails.RemoveRange(existingCommande.CommandesClients ?? new List<CommandeClientDetail>());

            // Ajouter les nouvelles lignes
            existingCommande.CommandesClients = commandeDto.Details.Select(d => new CommandeClientDetail
            {
                CommandeClientId = id,
                ArticleId = d.ArticleId,
                Quantite = d.Quantite
            }).ToList();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommandeClientExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/CommandeClients
        [HttpPost]
        public async Task<ActionResult<CommandeClientDto>> PostCommandeClient(CommandeClientDto commandeDto)
        {
            // Mapper le DTO vers l'entité
            var commandeClient = new CommandeClient
            {
                Reference = commandeDto.Reference,
                Date = commandeDto.Date,
                Statut = commandeDto.Statut,
                ClientId = commandeDto.ClientId,
                CommandesClients = commandeDto.Details.Select(d => new CommandeClientDetail
                {
                    ArticleId = d.ArticleId,
                    Quantite = d.Quantite
                }).ToList()
            };

            _context.CommandesClients.Add(commandeClient);
            await _context.SaveChangesAsync();

            // Vérifier le réapprovisionnement automatique
            foreach (var detail in commandeClient.CommandesClients!)
            {
                var article = await _context.Articles
                    .Include(a => a.Fournisseur)
                    .FirstOrDefaultAsync(a => a.Id == detail.ArticleId);

                if (article != null && article.ReaproAuto)
                {
                    // Stock après cette commande
                    var stockDisponibleApresCommande = article.QuantiteActuelle - article.QuantiteReservee - detail.Quantite;

                    System.Diagnostics.Debug.WriteLine($"Article {article.Id}: Stock={article.QuantiteActuelle}, Reservé={article.QuantiteReservee}, Commande={detail.Quantite}, Dispo={stockDisponibleApresCommande}, Seuil={article.SeuilMinimum}");

                    if (stockDisponibleApresCommande < article.SeuilMinimum)
                    {
                        // Calculer quantité pour revenir à SeuilMinimum * 2
                        var quantiteACommander = (article.SeuilMinimum * 2) - stockDisponibleApresCommande;

                        var commandeAuto = new CommandeFournisseur
                        {
                            Reference = $"AUTO-{DateTime.UtcNow:yyyyMMddHHmmss}",
                            DateCommande = DateTime.UtcNow,
                            Statut = "En attente",
                            FournisseurId = article.FournisseurId,
                            CommandeFournisseurDetails = new List<CommandeFournisseurDetail>
                    {
                        new CommandeFournisseurDetail
                        {
                            ArticleId = article.Id,
                            Quantite = quantiteACommander
                        }
                    }
                        };

                        _context.CommandesFournisseurs.Add(commandeAuto); // ← ICI, DANS LE IF !
                    }
                }
            }

            await _context.SaveChangesAsync();

            // Recharger avec les includes pour retourner un DTO complet
            var savedCommande = await _context.CommandesClients
                .Include(cc => cc.Client)
                .Include(cc => cc.CommandesClients!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cc => cc.Id == commandeClient.Id);

            return CreatedAtAction("GetCommandeClient", new { id = commandeClient.Id }, MapToDto(savedCommande!));
        }

        // DELETE: api/CommandeClients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommandeClient(int id)
        {
            var commandeClient = await _context.CommandesClients.FindAsync(id);
            if (commandeClient == null)
            {
                return NotFound();
            }

            _context.CommandesClients.Remove(commandeClient);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CommandeClientExists(int id)
        {
            return _context.CommandesClients.Any(e => e.Id == id);
        }
    }
}
