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
    public class ArticlesController : ControllerBase
    {
        private readonly VinoContext _context;

        public ArticlesController(VinoContext context)
        {
            _context = context;
        }

        // GET: api/Articles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetArticles([FromQuery] int? top = null)
        {
            IQueryable<Article> query = _context.Articles
                .Include(a => a.Fournisseur)
                .Include(a => a.FamilleArticle);

            if (top.HasValue && top.Value > 0)
            {
                query = query.Take(top.Value);
            }

            var articles = await query.ToListAsync();
            return Ok(articles.Select(a => a.ToDto()));
        }

        // GET: api/Articles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Article>> GetArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);

            if (article == null)
            {
                return NotFound();
            }

            return article;
        }

        // PUT: api/Articles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutArticle(int id, ArticleDto article)
        {
            if (id != article.Id)
            {
                return BadRequest();
            }
            
            var articleEntity = await _context.Articles.FindAsync(id);
            if (articleEntity == null)
            {
                return NotFound();
            }

            articleEntity.UpdateFromDto(article);

            _context.Entry(articleEntity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArticleExists(id))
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

        // POST: api/Articles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ArticleDto>> PostArticle(ArticleDto article)
        {
            var newArticle = article.FromDto();

            _context.Articles.Add(newArticle);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetArticle", new { id = article.Id }, article);
        }

        // DELETE: api/Articles/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound();
            }

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ArticleExists(int id)
        {
            return _context.Articles.Any(e => e.Id == id);
        }

        [HttpGet("search")]
        [AllowAnonymous] // Permet la recherche sans authentification
        public async Task<ActionResult<IEnumerable<ArticleSearchResultDto>>> SearchArticles([FromQuery] string query, [FromQuery] int limit = 5)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 3)
                return BadRequest("Query must be at least 3 characters");

            var articles = await _context.Articles
                .Include(a => a.FamilleArticle)
                .Where(a => EF.Functions.ILike(a.Libelle, $"%{query}%") || EF.Functions.ILike(a.Reference, $"%{query}%"))
                .OrderByDescending(a => EF.Functions.ILike(a.Libelle, $"{query}%")) // Priorité aux résultats qui commencent par la requête
                .ThenBy(a => a.Libelle)
                .Take(limit)
                .Select(a => new ArticleSearchResultDto
                {
                    Id = a.Id,
                    Reference = a.Reference,
                    Libelle = a.Libelle,
                    PrixUnitaireClient = a.PrixUnitaireClient,
                    QuantiteActuelle = a.QuantiteActuelle,
                    FamilleLibelle = a.FamilleArticle!.Libelle,
                    ImageUrl = a.ImageUrl
                })
                .ToListAsync();

            return Ok(articles);
        }
    }
}
