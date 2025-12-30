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
    public class CommandeFournisseurDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeFournisseurDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeFournisseurDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeFournisseurDetail>>> GetCommandeFournisseurDetails()
        {
            return await _context.CommandeFournisseurDetails.ToListAsync();
        }

        // GET: api/CommandeFournisseurDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeFournisseurDetail>> GetCommandeFournisseurDetail(int id)
        {
            var commandeFournisseurDetail = await _context.CommandeFournisseurDetails.FindAsync(id);

            if (commandeFournisseurDetail == null)
            {
                return NotFound();
            }

            return commandeFournisseurDetail;
        }

        // PUT: api/CommandeFournisseurDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeFournisseurDetail(int id, CommandeFournisseurDetail commandeFournisseurDetail)
        {
            if (id != commandeFournisseurDetail.Id)
            {
                return BadRequest();
            }

            _context.Entry(commandeFournisseurDetail).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommandeFournisseurDetailExists(id))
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

        // POST: api/CommandeFournisseurDetails
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CommandeFournisseurDetail>> PostCommandeFournisseurDetail(CommandeFournisseurDetail commandeFournisseurDetail)
        {
            _context.CommandeFournisseurDetails.Add(commandeFournisseurDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCommandeFournisseurDetail", new { id = commandeFournisseurDetail.Id }, commandeFournisseurDetail);
        }

        // DELETE: api/CommandeFournisseurDetails/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommandeFournisseurDetail(int id)
        {
            var commandeFournisseurDetail = await _context.CommandeFournisseurDetails.FindAsync(id);
            if (commandeFournisseurDetail == null)
            {
                return NotFound();
            }

            _context.CommandeFournisseurDetails.Remove(commandeFournisseurDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CommandeFournisseurDetailExists(int id)
        {
            return _context.CommandeFournisseurDetails.Any(e => e.Id == id);
        }
    }
}
