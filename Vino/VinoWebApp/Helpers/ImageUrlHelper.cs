namespace VinoWebApp.Helpers
{
    public static class ImageUrlHelper
    {
        public static string GetImageUrl(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return "/images/placeholder-wine.png";
            }

            // Si l'URL est relative, ajouter l'URL de base de l'API
            if (imageUrl.StartsWith("/"))
            {
                return $"https://localhost:56498{imageUrl}";
            }

            return imageUrl;
        }
    }
}
