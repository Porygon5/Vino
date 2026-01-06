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
    public class CommandeFournisseurDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public CommandeFournisseurDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/CommandeFournisseurDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandeDetailDto>>> GetCommandeFournisseurDetails()
        {
            var details = await _context.CommandeFournisseurDetails
                .Include(d => d.Article)
                .ToListAsync();
            return Ok(details.Select(d => d.ToDto()));
        }

        // GET: api/CommandeFournisseurDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeDetailDto>> GetCommandeFournisseurDetail(int id)
        {
            var commandeFournisseurDetail = await _context.CommandeFournisseurDetails
                .Include(d => d.Article)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (commandeFournisseurDetail == null)
            {
                return NotFound();
            }

            return commandeFournisseurDetail.ToDto();
        }

        // PUT: api/CommandeFournisseurDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeFournisseurDetail(int id, CommandeDetailDto commandeDetailDto)
        {
            if (id != commandeDetailDto.Id)
            {
                return BadRequest();
            }

            var commandeFournisseurDetail = await _context.CommandeFournisseurDetails.FindAsync(id);
            if (commandeFournisseurDetail == null)
            {
                return NotFound();
            }

            commandeFournisseurDetail.UpdateFromDto(commandeDetailDto);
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
        public async Task<ActionResult<CommandeDetailDto>> PostCommandeFournisseurDetail(CommandeDetailDto commandeDetailDto)
        {
            var commandeFournisseurDetail = commandeDetailDto.FromDtoToCommandeFournisseur();
            _context.CommandeFournisseurDetails.Add(commandeFournisseurDetail);
            await _context.SaveChangesAsync();

            var savedDetail = await _context.CommandeFournisseurDetails
                .Include(d => d.Article)
                .FirstOrDefaultAsync(d => d.Id == commandeFournisseurDetail.Id);

            return CreatedAtAction("GetCommandeFournisseurDetail", new { id = commandeFournisseurDetail.Id }, savedDetail!.ToDto());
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
