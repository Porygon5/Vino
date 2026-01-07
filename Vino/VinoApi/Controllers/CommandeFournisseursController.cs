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
using VinoTransverse.Extensions;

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
        public async Task<ActionResult<IEnumerable<CommandeFournisseurDto>>> GetCommandesFournisseurs()
        {
            var commandes = await _context.CommandesFournisseurs
                .Include(cf => cf.Fournisseur)
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .ToListAsync();

            return Ok(commandes.Select(c => c.ToDto()));
        }

        // GET: api/CommandeFournisseurs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeFournisseurDto>> GetCommandeFournisseur(int id)
        {
            var commandeFournisseur = await _context.CommandesFournisseurs
                .Include(cf => cf.Fournisseur)
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cf => cf.Id == id);

            if (commandeFournisseur == null)
            {
                return NotFound();
            }

            return commandeFournisseur.ToDto();
        }

        // PUT: api/CommandeFournisseurs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeFournisseur(int id, CommandeFournisseurDto commandeDto)
        {
            if (id != commandeDto.Id)
            {
                return BadRequest();
            }

            var existingCommande = await _context.CommandesFournisseurs
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cf => cf.Id == id);

            if (existingCommande == null)
            {
                return NotFound();
            }

            var ancienStatut = existingCommande.Statut;
            var nouveauStatut = commandeDto.Statut;

            // Mise à jour des propriétés de base
            existingCommande.UpdateFromDto(commandeDto);

            // Mise à jour des détails
            // Supprimer les anciens détails
            if (existingCommande.CommandeFournisseurDetails != null)
            {
                _context.CommandeFournisseurDetails.RemoveRange(existingCommande.CommandeFournisseurDetails);
            }

            // Ajouter les nouveaux détails
            existingCommande.CommandeFournisseurDetails = commandeDto.Details.Select(d => new CommandeFournisseurDetail
            {
                CommandeFournisseurId = id,
                ArticleId = d.ArticleId,
                Quantite = d.Quantite
            }).ToList();

            // Gestion du stock si passage en "Livrée"
            if (ancienStatut != "Livrée" && nouveauStatut == "Livrée")
            {
                foreach (var detail in existingCommande.CommandeFournisseurDetails)
                {
                    detail.Article = await _context.Articles.FindAsync(detail.ArticleId);

                    if (detail.Article != null)
                    {
                        int quantiteRecue = detail.Quantite;

                        // On couvre d'abord les réservations (commandes en attente)
                        int quantitePourReservations = Math.Min(detail.Article.QuantiteReservee, quantiteRecue);
                        detail.Article.QuantiteReservee -= quantitePourReservations;

                        // Le reste va dans le stock disponible
                        int surplus = quantiteRecue - quantitePourReservations;
                        detail.Article.QuantiteActuelle += surplus;
                    }
                }
            }

            if (ancienStatut == "Livrée" && nouveauStatut != "Livrée")
            {
                foreach (var detail in existingCommande.CommandeFournisseurDetails)
                {
                    var article = await _context.Articles.FindAsync(detail.ArticleId);
                    if (article != null)
                    {
                        article.QuantiteActuelle -= detail.Quantite;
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
        public async Task<ActionResult<CommandeFournisseurDto>> PostCommandeFournisseur(CommandeFournisseur commandeFournisseur)
        {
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

            var savedCommande = await _context.CommandesFournisseurs
                .Include(cf => cf.Fournisseur)
                .Include(cf => cf.CommandeFournisseurDetails!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cf => cf.Id == commandeFournisseur.Id);

            return CreatedAtAction("GetCommandeFournisseur", new { id = commandeFournisseur.Id }, savedCommande!.ToDto());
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
