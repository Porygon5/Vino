using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinoModel.Context;
using VinoModel.Entities;

namespace VinoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandeFournisseursController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeFournisseursController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeFournisseurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeFournisseur>>> GetCommandesFournisseurs()
        {
            return await _context.CommandesFournisseurs.ToListAsync();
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
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeFournisseur(int id, CommandeFournisseur commandeFournisseur)
        {
            if (id != commandeFournisseur.Id)
            {
                return BadRequest();
            }

            _context.Entry(commandeFournisseur).State = EntityState.Modified;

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
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CommandeFournisseur>> PostCommandeFournisseur(CommandeFournisseur commandeFournisseur)
        {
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
