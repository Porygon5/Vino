using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinoModel.Context;
using VinoModel.Entities;
using VinoTransverse.Dto;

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
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetArticles()
        {
            //return await _context.Articles.ToListAsync();
            return await _context.Articles
                .Include(a => a.Fournisseur)
                .Include(a => a.FamilleArticle)
                .Select(a => new ArticleDto
                {
                    Id = a.Id,
                    Reference = a.Reference,
                    Description = a.Description,
                    Libelle = a.Libelle,
                    PrixUnitaireClient = a.PrixUnitaireClient,
                    PrixGroupeClient = a.PrixGroupeClient,
                    PrixUnitaireFournisseur = a.PrixUnitaireFournisseur,
                    Annee = a.Annee,
                    Maison = a.Maison,
                    Volume = a.Volume,
                    DegreAlcool = a.DegreAlcool,
                    DateCreation = a.DateCreation,
                    QuantiteActuelle = a.QuantiteActuelle,
                    QuantiteReservee = a.QuantiteReservee,
                    SeuilMinimum = a.SeuilMinimum,
                    ReaproAuto = a.ReaproAuto,
                    Fournisseur = new FournisseurDto
                    {
                        Id = a.Fournisseur!.Id,
                        Nom = a.Fournisseur.Nom,
                        Mail = a.Fournisseur.Mail,
                        Telephone = a.Fournisseur.Telephone
                    },
                    FamilleArticle = new FamilleArticleDto
                    {
                        Id = a.FamilleArticle!.Id,
                        Libelle = a.FamilleArticle.Libelle
                    } 
                })
                .ToListAsync();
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

            articleEntity.Reference = article.Reference;
            articleEntity.Description = article.Description;
            articleEntity.Libelle = article.Libelle;
            articleEntity.PrixUnitaireClient = article.PrixUnitaireClient;
            articleEntity.PrixGroupeClient = article.PrixGroupeClient;
            articleEntity.PrixUnitaireFournisseur = article.PrixUnitaireFournisseur;
            articleEntity.Annee = article.Annee;
            articleEntity.Maison = article.Maison;
            articleEntity.Volume = article.Volume;
            articleEntity.DegreAlcool = article.DegreAlcool;
            articleEntity.DateCreation = article.DateCreation;
            articleEntity.QuantiteActuelle = article.QuantiteActuelle;
            articleEntity.QuantiteReservee = article.QuantiteReservee;
            articleEntity.SeuilMinimum = article.SeuilMinimum;
            articleEntity.ReaproAuto = article.ReaproAuto;
            articleEntity.FournisseurId = article.Fournisseur != null ? article.Fournisseur.Id : articleEntity.FournisseurId;
            articleEntity.FamilleArticleId = article.FamilleArticle != null ? article.FamilleArticle.Id : articleEntity.FamilleArticleId;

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
        [HttpPost]
        public async Task<ActionResult<ArticleDto>> PostArticle(ArticleDto article)
        {
            var newArticle = new Article
            {
                Reference = article.Reference,
                Description = article.Description,
                Libelle = article.Libelle,
                PrixUnitaireClient = article.PrixUnitaireClient,
                PrixGroupeClient = article.PrixGroupeClient,
                PrixUnitaireFournisseur = article.PrixUnitaireFournisseur,
                Annee = article.Annee,
                Maison = article.Maison,
                Volume = article.Volume,
                DegreAlcool = article.DegreAlcool,
                DateCreation = article.DateCreation,
                QuantiteActuelle = article.QuantiteActuelle,
                QuantiteReservee = article.QuantiteReservee,
                SeuilMinimum = article.SeuilMinimum,
                ReaproAuto = article.ReaproAuto,
                FournisseurId = article.Fournisseur != null ? article.Fournisseur.Id : 0,
                FamilleArticleId = article.FamilleArticle != null ? article.FamilleArticle.Id : 0
            };

            _context.Articles.Add(newArticle);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetArticle", new { id = article.Id }, article);
        }

        // DELETE: api/Articles/5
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

        // PUT: api/Articles/5/reappro
        [HttpPut("{id}/reappro")]
        public async Task<IActionResult> UpdateReappro(int id, [FromBody] bool reaproAuto)
        {
            var article = await _context.Articles.FindAsync(id);

            if (article == null)
            {
                return NotFound();
            }

            article.ReaproAuto = reaproAuto;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
