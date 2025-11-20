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
    public class InventaireDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public InventaireDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/InventaireDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventaireDetail>>> GetInventaireDetails()
        {
            return await _context.InventaireDetails.ToListAsync();
        }

        // GET: api/InventaireDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InventaireDetail>> GetInventaireDetail(int id)
        {
            var inventaireDetail = await _context.InventaireDetails.FindAsync(id);

            if (inventaireDetail == null)
            {
                return NotFound();
            }

            return inventaireDetail;
        }

        // PUT: api/InventaireDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventaireDetail(int id, InventaireDetail inventaireDetail)
        {
            if (id != inventaireDetail.Id)
            {
                return BadRequest();
            }

            _context.Entry(inventaireDetail).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventaireDetailExists(id))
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

        // POST: api/InventaireDetails
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<InventaireDetail>> PostInventaireDetail(InventaireDetail inventaireDetail)
        {
            _context.InventaireDetails.Add(inventaireDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInventaireDetail", new { id = inventaireDetail.Id }, inventaireDetail);
        }

        // DELETE: api/InventaireDetails/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventaireDetail(int id)
        {
            var inventaireDetail = await _context.InventaireDetails.FindAsync(id);
            if (inventaireDetail == null)
            {
                return NotFound();
            }

            _context.InventaireDetails.Remove(inventaireDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventaireDetailExists(int id)
        {
            return _context.InventaireDetails.Any(e => e.Id == id);
        }
    }
}
