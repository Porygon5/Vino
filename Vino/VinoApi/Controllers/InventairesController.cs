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
    public class InventairesController : ControllerBase
    {
        private readonly VinoContext _context;

        public InventairesController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/Inventaires
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventaireDto>>> GetInventaires()
        {
            return await _context.Inventaires
                .Include(i => i.InventaireDetails)!
                .ThenInclude(d => d.Article)
                .Select(i => new InventaireDto
                {
                    Id = i.Id,
                    Date = i.Date,
                    EstClos = i.EstClos,
                    InventaireDetails = i.InventaireDetails!
                    .Select(d => new InventaireDetailDto
                    {
                        Id = d.Id,
                        QuantiteAvant = d.QuantiteAvant,
                        QuantiteApres = d.QuantiteApres,
                        Article = d.Article != null ? new ArticleDto
                        {
                            Id = d.Article.Id,
                            Reference = d.Article.Reference,
                            Description = d.Article.Description,
                            Libelle = d.Article.Libelle,
                            Annee = d.Article.Annee,
                            Maison = d.Article.Maison,
                            Volume = d.Article.Volume,
                            DateCreation = d.Article.DateCreation,
                            QuantiteActuelle = d.Article.QuantiteActuelle,
                            QuantiteReservee = d.Article.QuantiteReservee
                        } : null
                    }).ToList()
                })
                .OrderByDescending(i => i.Date)
                .ToListAsync();
        }

        // GET: api/Inventaires/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Inventaire>> GetInventaire(int id)
        {
            var inventaire = await _context.Inventaires.FindAsync(id);

            if (inventaire == null)
            {
                return NotFound();
            }

            return inventaire;
        }

        // PUT: api/Inventaires/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventaire(int id, InventaireDto inventaire)
        {
            if (id != inventaire.Id)
            {
                return BadRequest();
            }

            var inventaireEntity = await _context.Inventaires
                .Include(i => i.InventaireDetails)
                .FirstOrDefaultAsync(i => i.Id == id);
            
            if (inventaireEntity == null)
            {
                return NotFound();
            }

            inventaireEntity.Date = inventaire.Date.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(inventaire.Date, DateTimeKind.Utc)
                : inventaire.Date.ToUniversalTime();
            inventaireEntity.EstClos = inventaire.EstClos;

            foreach (var detailDto in inventaire.InventaireDetails ?? new List<InventaireDetailDto>())
            {
                var existingDetail = inventaireEntity.InventaireDetails!
                    .FirstOrDefault(d => d.Id == detailDto.Id);
                
                if (existingDetail != null)
                {
                    existingDetail.QuantiteAvant = detailDto.QuantiteAvant;
                    existingDetail.QuantiteApres = detailDto.QuantiteApres;
                    existingDetail.ArticleId = detailDto.Article?.Id ?? 0;
                }
                else
                {
                    inventaireEntity.InventaireDetails!.Add(new InventaireDetail
                    {
                        QuantiteAvant = detailDto.QuantiteAvant,
                        QuantiteApres = detailDto.QuantiteApres,
                        ArticleId = detailDto.Article?.Id ?? 0
                    });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventaireExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/Inventaires
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<InventaireDto>> PostInventaire(InventaireDto inventaire)
        {
            var newInventaire = new Inventaire
            {
                Date = inventaire.Date.Kind == DateTimeKind.Unspecified 
                    ? DateTime.SpecifyKind(inventaire.Date, DateTimeKind.Utc)
                    : inventaire.Date.ToUniversalTime(),
                EstClos = inventaire.EstClos,
                InventaireDetails = inventaire.InventaireDetails?.Select(d => new InventaireDetail
                {
                    QuantiteAvant = d.QuantiteAvant,
                    QuantiteApres = d.QuantiteApres,
                    ArticleId = d.Article != null ? d.Article.Id : 0
                }).ToList()
            };
            _context.Inventaires.Add(newInventaire);
            await _context.SaveChangesAsync();

            var createdInventaire = await _context.Inventaires
                .Include(i => i.InventaireDetails!)
                .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(i => i.Id == newInventaire.Id);

            if (createdInventaire?.InventaireDetails != null)
            {
                foreach (var detail in createdInventaire.InventaireDetails)
                {
                    if (detail.Article != null)
                    {
                        detail.Article.QuantiteActuelle = detail.QuantiteApres;
                    }
                }
                await _context.SaveChangesAsync();
            }

            return CreatedAtAction("GetInventaire", new { id = newInventaire.Id }, inventaire);
        }

        // DELETE: api/Inventaires/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventaire(int id)
        {
            var inventaire = await _context.Inventaires.FindAsync(id);
            if (inventaire == null)
            {
                return NotFound();
            }

            _context.Inventaires.Remove(inventaire);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventaireExists(int id)
        {
            return _context.Inventaires.Any(e => e.Id == id);
        }
    }
}
