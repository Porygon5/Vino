using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class FournisseursController : ControllerBase
    {
        private readonly VinoContext _context;

        public FournisseursController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/Fournisseurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FournisseurDto>>> GetFournisseurs()
        {

            return await _context.Fournisseurs
            .Select(f => new FournisseurDto
                {
                    Id = f.Id,
                    Nom = f.Nom,
                    Mail = f.Mail,
                    Telephone = f.Telephone
                })
            .ToListAsync();
        }

        // GET: api/Fournisseurs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fournisseur>> GetFournisseur(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);

            if (fournisseur == null)
            {
                return NotFound();
            }

            return fournisseur;
        }

        // PUT: api/Fournisseurs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFournisseur(int id, FournisseurDto fournisseur)
        {
            if (id != fournisseur.Id)
            {
                return BadRequest();
            }

            var existingFournisseur = await _context.Fournisseurs.FindAsync(id);
            if (existingFournisseur == null)
            {
                return NotFound();
            }

            existingFournisseur.Nom = fournisseur.Nom;
            existingFournisseur.Mail = fournisseur.Mail;
            existingFournisseur.Telephone = fournisseur.Telephone;

            _context.Entry(existingFournisseur).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FournisseurExists(id))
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

        // POST: api/Fournisseurs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FournisseurDto>> PostFournisseur(FournisseurDto fournisseur)
        {
            var newFournisseur = new Fournisseur
            {
                Nom = fournisseur.Nom,
                Mail = fournisseur.Mail,
                Telephone = fournisseur.Telephone
            };

            _context.Fournisseurs.Add(newFournisseur);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFournisseur", new { id = newFournisseur.Id }, newFournisseur);
        }

        // DELETE: api/Fournisseurs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFournisseur(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null)
            {
                return NotFound();
            }

            _context.Fournisseurs.Remove(fournisseur);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FournisseurExists(int id)
        {
            return _context.Fournisseurs.Any(e => e.Id == id);
        }
    }
}
