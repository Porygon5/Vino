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
    public class CommandeClientsController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeClientsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeClients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeClient>>> GetCommandesClients()
        {
            return await _context.CommandesClients.ToListAsync();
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
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeClient(int id, CommandeClient commandeClient)
        {
            if (id != commandeClient.Id)
            {
                return BadRequest();
            }

            _context.Entry(commandeClient).State = EntityState.Modified;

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
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CommandeClient>> PostCommandeClient(CommandeClient commandeClient)
        {
            _context.CommandesClients.Add(commandeClient);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCommandeClient", new { id = commandeClient.Id }, commandeClient);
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
