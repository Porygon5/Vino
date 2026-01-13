using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VinoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImagesController : ControllerBase
    {
        private readonly string _imagePath;

        public ImagesController(IWebHostEnvironment environment)
        {
            // Dossier où seront stockées les images
            _imagePath = Path.Combine(environment.WebRootPath, "images", "articles");
            
            // Créer le dossier s'il n'existe pas
            if (!Directory.Exists(_imagePath))
            {
                Directory.CreateDirectory(_imagePath);
            }
        }

        /// <summary>
        /// Upload une image pour un article
        /// </summary>
        [HttpPost("upload")]
        public async Task<ActionResult<string>> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Aucun fichier fourni");

            // Vérifier le type de fichier
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
                return BadRequest("Format de fichier non autorisé. Utilisez jpg, jpeg, png ou webp");

            // Vérifier la taille (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("Le fichier est trop volumineux. Taille max : 5MB");

            try
            {
                // Générer un nom de fichier unique
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(_imagePath, fileName);

                // Sauvegarder le fichier
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Retourner l'URL relative
                var imageUrl = $"/images/articles/{fileName}";
                return Ok(new { imageUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de l'upload : {ex.Message}");
            }
        }

        /// <summary>
        /// Supprimer une image
        /// </summary>
        [HttpDelete]
        public IActionResult DeleteImage([FromQuery] string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return BadRequest("URL d'image manquante");

            try
            {
                // Extraire le nom du fichier de l'URL
                var fileName = Path.GetFileName(imageUrl);
                var filePath = Path.Combine(_imagePath, fileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    return Ok(new { message = "Image supprimée avec succès" });
                }

                return NotFound("Image non trouvée");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la suppression : {ex.Message}");
            }
        }
    }
}
