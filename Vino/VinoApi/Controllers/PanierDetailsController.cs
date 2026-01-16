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
    public class PanierDetailsController : ControllerBase
    {
        private readonly VinoContext _context;

        public PanierDetailsController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/PanierDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PanierDetailDto>>> GetPanierDetails(int ClientId)
        {
            var panierDetails = await _context.PanierDetails
                .Include(pd => pd.Article)
                .Where(pd => pd.ClientId == ClientId)
                .ToListAsync();
            return Ok(panierDetails.Select(pd => pd.ToDto()));
        }

        // GET: api/PanierDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PanierDetailDto>> GetPanierDetail(int id)
        {
            var panierDetail = await _context.PanierDetails
                .Include(pd => pd.Article)
                .FirstOrDefaultAsync(pd => pd.Id == id);

            if (panierDetail == null)
            {
                return NotFound();
            }

            return panierDetail.ToDto();
        }

        // PUT: api/PanierDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPanierDetail(int id, PanierDetailDto panierDetailDto)
        {
            if (id != panierDetailDto.Id)
            {
                return BadRequest();
            }

            var panierDetail = await _context.PanierDetails.FindAsync(id);
            if (panierDetail == null)
            {
                return NotFound();
            }

            panierDetail.UpdateFromDto(panierDetailDto);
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

        // PUT: api/PanierDetails/{clientId}/{articleId}
        [HttpPut("{clientId}/{articleId}")]
        public async Task<IActionResult> PutPanierDetailByClientAndArticle(int clientId, int articleId, PanierDetailDto panierDetailDto)
        {
            var panierDetail = await _context.PanierDetails
                .FirstOrDefaultAsync(pd => pd.ClientId == clientId && pd.ArticleId == articleId);
            
            if (panierDetail == null)
            {
                return NotFound();
            }

            panierDetail.UpdateFromDto(panierDetailDto);
            _context.Entry(panierDetail).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PanierDetailExists(panierDetail.Id))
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
        public async Task<ActionResult<PanierDetailDto>> PostPanierDetail(PanierDetailDto panierDetailDto)
        {
            var panierDetail = panierDetailDto.FromDto();
            _context.PanierDetails.Add(panierDetail);
            await _context.SaveChangesAsync();

            var savedPanierDetail = await _context.PanierDetails
                .Include(pd => pd.Article)
                .FirstOrDefaultAsync(pd => pd.Id == panierDetail.Id);

            return CreatedAtAction("GetPanierDetail", new { id = panierDetail.Id }, savedPanierDetail!.ToDto());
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

        // DELETE: api/PanierDetails/{clientId}/{articleId}
        [HttpDelete("{clientId}/{articleId}")]
        public async Task<IActionResult> DeletePanierDetailByClientAndArticle(int clientId, int articleId)
        {
            var panierDetail = await _context.PanierDetails
                .FirstOrDefaultAsync(pd => pd.ClientId == clientId && pd.ArticleId == articleId);
            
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
