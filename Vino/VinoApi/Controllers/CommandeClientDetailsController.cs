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

namespace VinoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommandeClientDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeClientDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeClientDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeClientDetail>>> GetCommandeClientDetails()
        {
            return await _context.CommandeClientDetails.ToListAsync();
        }

        // GET: api/CommandeClientDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeClientDetail>> GetCommandeClientDetail(int id)
        {
            var commandeClientDetail = await _context.CommandeClientDetails.FindAsync(id);

            if (commandeClientDetail == null)
            {
                return NotFound();
            }

            return commandeClientDetail;
        }

        // PUT: api/CommandeClientDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeClientDetail(int id, CommandeClientDetail commandeClientDetail)
        {
            if (id != commandeClientDetail.Id)
            {
                return BadRequest();
            }

            _context.Entry(commandeClientDetail).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommandeClientDetailExists(id))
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

        // POST: api/CommandeClientDetails
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CommandeClientDetail>> PostCommandeClientDetail(CommandeClientDetail commandeClientDetail)
        {
            _context.CommandeClientDetails.Add(commandeClientDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCommandeClientDetail", new { id = commandeClientDetail.Id }, commandeClientDetail);
        }

        // DELETE: api/CommandeClientDetails/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommandeClientDetail(int id)
        {
            var commandeClientDetail = await _context.CommandeClientDetails.FindAsync(id);
            if (commandeClientDetail == null)
            {
                return NotFound();
            }

            _context.CommandeClientDetails.Remove(commandeClientDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CommandeClientDetailExists(int id)
        {
            return _context.CommandeClientDetails.Any(e => e.Id == id);
        }
    }
}
