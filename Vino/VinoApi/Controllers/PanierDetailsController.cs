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
    public class PanierDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public PanierDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/PanierDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PanierDetail>>> GetPanierDetails()
        {
            return await _context.PanierDetails.ToListAsync();
        }

        // GET: api/PanierDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PanierDetail>> GetPanierDetail(int id)
        {
            var panierDetail = await _context.PanierDetails.FindAsync(id);

            if (panierDetail == null)
            {
                return NotFound();
            }

            return panierDetail;
        }

        // PUT: api/PanierDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPanierDetail(int id, PanierDetail panierDetail)
        {
            if (id != panierDetail.Id)
            {
                return BadRequest();
            }

            _context.Entry(panierDetail).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PanierDetailExists(id))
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

        // POST: api/PanierDetails
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PanierDetail>> PostPanierDetail(PanierDetail panierDetail)
        {
            _context.PanierDetails.Add(panierDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPanierDetail", new { id = panierDetail.Id }, panierDetail);
        }

        // DELETE: api/PanierDetails/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePanierDetail(int id)
        {
            var panierDetail = await _context.PanierDetails.FindAsync(id);
            if (panierDetail == null)
            {
                return NotFound();
            }

            _context.PanierDetails.Remove(panierDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PanierDetailExists(int id)
        {
            return _context.PanierDetails.Any(e => e.Id == id);
        }
    }
}
