using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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

            return Ok(commandes.Select(c => c.ToDto()));
        }

        // GET: api/CommandeClients/utilisateur/5/historique
        [HttpGet("utilisateur/{userId}/historique")]
        public async Task<ActionResult<IEnumerable<CommandeClientDto>>> GetHistoriqueUtilisateur(int userId)
        {
            var commandes = await _context.CommandesClients
                .Include(cc => cc.Client)
                .Include(cc => cc.CommandesClients!)
                    .ThenInclude(d => d.Article)
                        .ThenInclude(a => a!.FamilleArticle)
                .Where(cc => cc.ClientId == userId)
                .OrderByDescending(cc => cc.Date)
                .ToListAsync();

            return Ok(commandes.Select(c => c.ToDto()));
        }

        // GET: api/CommandeClients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeClientDto>> GetCommandeClient(int id)
        {
            var commandeClient = await _context.CommandesClients
                .Include(cc => cc.Client)
                .Include(cc => cc.CommandesClients!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cc => cc.Id == id);

            if (commandeClient == null)
            {
                return NotFound();
            }

            return commandeClient.ToDto();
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

            existingCommande.UpdateFromDto(commandeDto);

            _context.CommandeClientDetails.RemoveRange(existingCommande.CommandesClients ?? new List<CommandeClientDetail>());

            existingCommande.CommandesClients = commandeDto.Details.Select(d => d.FromDtoToCommandeClient()).ToList();

            foreach (var detail in existingCommande.CommandesClients)
            {
                detail.CommandeClientId = id;
            }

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
            var commandeClient = commandeDto.FromDto();

            _context.CommandesClients.Add(commandeClient);
            await _context.SaveChangesAsync();

            foreach (var detail in commandeClient.CommandesClients!)
            {
                var article = await _context.Articles
                    .Include(a => a.Fournisseur)
                    .FirstOrDefaultAsync(a => a.Id == detail.ArticleId);


                if (article != null)
                {
                    var stockDisponibleApresCommande = article.QuantiteActuelle - article.QuantiteReservee - detail.Quantite;

                    if (stockDisponibleApresCommande > article.SeuilMinimum)
                    {
                        article.QuantiteActuelle -= detail.Quantite;
                        commandeClient.Statut = "En préparation";
                    }
                    else
                    {
                        article.QuantiteReservee += detail.Quantite;

                        if (article.ReaproAuto)
                        {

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

                            _context.CommandesFournisseurs.Add(commandeAuto);
                        }
                    }
                }
            }

            var panierArticles = _context.PanierDetails.Where(p => p.ClientId == commandeClient.ClientId);
            _context.PanierDetails.RemoveRange(panierArticles);

            await _context.SaveChangesAsync();

            var savedCommande = await _context.CommandesClients
                .Include(cc => cc.Client)
                .Include(cc => cc.CommandesClients!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(cc => cc.Id == commandeClient.Id);

            return CreatedAtAction("GetCommandeClient", new { id = commandeClient.Id }, savedCommande!.ToDto());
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
