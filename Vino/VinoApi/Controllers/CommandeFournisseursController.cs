using System;
using System.Collections.Generic;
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
    public class CommandeFournisseursController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeFournisseursController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeFournisseurs
        [HttpGet]
        // GET: api/CommandeFournisseurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeFournisseurDto>>> GetCommandesFournisseurs()
        {
            var commandes = await _context.CommandesFournisseurs
                .Include(cf => cf.Fournisseur)
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .ToListAsync();

            return commandes.Select(MapToDto).ToList();
        }

        private CommandeFournisseurDto MapToDto(CommandeFournisseur commande)
        {
            return new CommandeFournisseurDto
            {
                Id = commande.Id,
                Reference = commande.Reference,
                DateCommande = commande.DateCommande,
                Statut = commande.Statut,
                FournisseurId = commande.FournisseurId,
                FournisseurNom = commande.Fournisseur?.Nom ?? string.Empty,
                Details = commande.CommandeFournisseurDetails?.Select(d => new CommandeDetailDto
                {
                    Id = d.Id,
                    ArticleId = d.ArticleId,
                    ArticleReference = d.Article?.Reference ?? string.Empty,
                    ArticleLibelle = d.Article?.Libelle ?? string.Empty,
                    Quantite = d.Quantite,
                    PrixUnitaire = d.Article?.PrixUnitaireFournisseur ?? 0
                }).ToList() ?? new List<CommandeDetailDto>()
            };
        }

        // GET: api/CommandeFournisseurs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeFournisseur>> GetCommandeFournisseur(int id)
        {
            var commandeFournisseur = await _context.CommandesFournisseurs.FindAsync(id);

            if (commandeFournisseur == null)
            {
                return NotFound();
            }

            return commandeFournisseur;
        }

        // PUT: api/CommandeFournisseurs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeFournisseur(int id, CommandeFournisseurDto commandeDto)
        {
            if (id != commandeDto.Id)
            {
                return BadRequest();
            }

            // Charger la commande existante avec ses détails
            var existingCommande = await _context.CommandesFournisseurs
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cf => cf.Id == id);

            if (existingCommande == null)
            {
                return NotFound();
            }

            // Sauvegarder l'ancien statut
            var ancienStatut = existingCommande.Statut;
            var nouveauStatut = commandeDto.Statut;

            // Mettre à jour les propriétés de base
            existingCommande.Reference = commandeDto.Reference;
            existingCommande.DateCommande = commandeDto.DateCommande;
            existingCommande.Statut = commandeDto.Statut;
            existingCommande.FournisseurId = commandeDto.FournisseurId;

            // Si le statut passe à "Livrée", augmenter le stock
            if (ancienStatut != "Livrée" && nouveauStatut == "Livrée")
            {
                foreach (var detail in existingCommande.CommandeFournisseurDetails!)
                {
                    if (detail.Article != null)
                    {
                        detail.Article.QuantiteActuelle += detail.Quantite;
                    }
                }
            }

            // Si le statut revient en arrière (de "Livrée" à autre chose), diminuer le stock
            if (ancienStatut == "Livrée" && nouveauStatut != "Livrée")
            {
                foreach (var detail in existingCommande.CommandeFournisseurDetails!)
                {
                    if (detail.Article != null)
                    {
                        detail.Article.QuantiteActuelle -= detail.Quantite;
                    }
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommandeFournisseurExists(id))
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

        // POST: api/CommandeFournisseurs
        [HttpPost]
        public async Task<ActionResult<CommandeFournisseur>> PostCommandeFournisseur(CommandeFournisseur commandeFournisseur)
        {
            // Générer une référence si elle n'existe pas
            if (string.IsNullOrEmpty(commandeFournisseur.Reference))
            {
                var derniere = await _context.CommandesFournisseurs
                    .OrderByDescending(cf => cf.Id)
                    .FirstOrDefaultAsync();
                
                int numero = (derniere?.Id ?? 0) + 1;
                commandeFournisseur.Reference = $"CF-{DateTime.Now:yyyy}-{numero:D4}";
            }

            _context.CommandesFournisseurs.Add(commandeFournisseur);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCommandeFournisseur", new { id = commandeFournisseur.Id }, commandeFournisseur);
        }

        // DELETE: api/CommandeFournisseurs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommandeFournisseur(int id)
        {
            var commandeFournisseur = await _context.CommandesFournisseurs.FindAsync(id);
            if (commandeFournisseur == null)
            {
                return NotFound();
            }

            _context.CommandesFournisseurs.Remove(commandeFournisseur);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CommandeFournisseurExists(int id)
        {
            return _context.CommandesFournisseurs.Any(e => e.Id == id);
        }
    }
}
