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
            var inventaires = await _context.Inventaires
                .Include(i => i.InventaireDetails)!
                .ThenInclude(d => d.Article)
                .OrderByDescending(i => i.Date)
                .ToListAsync();

            return Ok(inventaires.Select(i => i.ToDto()));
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
                .Include(i => i.InventaireDetails)!
                .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(i => i.Id == id);
            
            if (inventaireEntity == null)
            {
                return NotFound();
            }

            // Mémoriser si l'inventaire était déjà clos avant la mise à jour
            var etaitClos = inventaireEntity.EstClos;

            inventaireEntity.UpdateFromDto(inventaire);

            foreach (var detailDto in inventaire.InventaireDetails ?? new List<InventaireDetailDto>())
            {
                var existingDetail = inventaireEntity.InventaireDetails!
                    .FirstOrDefault(d => d.Id == detailDto.Id);
                
                if (existingDetail != null)
                {
                    existingDetail.UpdateFromDto(detailDto);
                }
                else
                {
                    inventaireEntity.InventaireDetails!.Add(detailDto.FromDto());
                }
            }

            // Si l'inventaire passe à clos, mettre à jour les stocks des articles
            if (inventaireEntity.EstClos == true && etaitClos != true)
            {
                foreach (var detail in inventaireEntity.InventaireDetails!)
                {
                    if (detail.Article != null)
                    {
                        detail.Article.QuantiteActuelle = detail.QuantiteApres;
                    }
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
            var newInventaire = inventaire.FromDto();
            _context.Inventaires.Add(newInventaire);
            await _context.SaveChangesAsync();

            var createdInventaire = await _context.Inventaires
                .Include(i => i.InventaireDetails!)
                .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(i => i.Id == newInventaire.Id);

            if (createdInventaire?.InventaireDetails != null && createdInventaire.EstClos == true)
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
