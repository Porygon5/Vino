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
    public class FamilleArticlesController : ControllerBase
    {
        private readonly VinoContext _context;

        public FamilleArticlesController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/FamilleArticles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FamilleArticle>>> GetFamillesArticles()
        {
            return await _context.FamillesArticles.ToListAsync();
        }

        // GET: api/FamilleArticles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FamilleArticle>> GetFamilleArticle(int id)
        {
            var familleArticle = await _context.FamillesArticles.FindAsync(id);

            if (familleArticle == null)
            {
                return NotFound();
            }

            return familleArticle;
        }

        // PUT: api/FamilleArticles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFamilleArticle(int id, FamilleArticle familleArticle)
        {
            if (id != familleArticle.Id)
            {
                return BadRequest();
            }

            _context.Entry(familleArticle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FamilleArticleExists(id))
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

        // POST: api/FamilleArticles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FamilleArticle>> PostFamilleArticle(FamilleArticle familleArticle)
        {
            _context.FamillesArticles.Add(familleArticle);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFamilleArticle", new { id = familleArticle.Id }, familleArticle);
        }

        // DELETE: api/FamilleArticles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFamilleArticle(int id)
        {
            var familleArticle = await _context.FamillesArticles.FindAsync(id);
            if (familleArticle == null)
            {
                return NotFound();
            }

            _context.FamillesArticles.Remove(familleArticle);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FamilleArticleExists(int id)
        {
            return _context.FamillesArticles.Any(e => e.Id == id);
        }
    }
}
