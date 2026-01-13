using Newtonsoft.Json;
using System.Net;
using System.Text;
using VinoTransverse.Dto;

namespace VinoWebApp.Services;

public class HttpClientService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationService _authService;
    private const string BaseAddress = "https://localhost:53366/";

    public HttpClientService(HttpClient httpClient, AuthenticationService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
        _httpClient.BaseAddress = new Uri(BaseAddress);
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    #region Authentication
    public async Task<bool> Login(string username, string password)
    {
        try
        {
            var json = JsonConvert.SerializeObject(new { email = username, password = password });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("login", content);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                
                // Désérialiser la réponse pour obtenir le token
                var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(resultat);
                
                if (!string.IsNullOrEmpty(loginResponse?.AccessToken))
                {
                    // Stocker le token
                    _authService.SetToken(loginResponse.AccessToken);
                    
                    // Ajouter le token aux en-têtes par défaut
                    _httpClient.DefaultRequestHeaders.Authorization = _authService.GetAuthorizationHeader();
                    
                    return true;
                }
                
                throw new Exception("Token non reçu du serveur");
            }
            else
            {
                throw new Exception($"Erreur de connexion: {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors de la connexion: {ex.Message}", ex);
        }
    }

    public void Logout()
    {
        _authService.ClearToken();
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public bool IsAuthenticated => _authService.IsAuthenticated;
    private void EnsureAuthorization()
    {
        if (!_authService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("Vous devez être connecté pour accéder à cette ressource.");
        }
    }
    #endregion

    #region Articles
    public async Task<List<ArticleDto>> GetArticles(CriteresFiltreArticleDto criteres)
    {
        try
        {

            var queryParams = new List<string>();

            // Ajouter les maisons
            if (criteres.Maisons != null && criteres.Maisons.Any())
            {
                foreach (var maison in criteres.Maisons)
                {
                    queryParams.Add($"Maisons={Uri.EscapeDataString(maison)}");
                }
            }

            // Ajouter les années
            if (criteres.Annees != null && criteres.Annees.Any())
            {
                foreach (var annee in criteres.Annees)
                {
                    queryParams.Add($"Annees={Uri.EscapeDataString(annee)}");
                }
            }

            // Ajouter les fournisseurs
            if (criteres.FournisseursIds != null && criteres.FournisseursIds.Any())
            {
                foreach (var id in criteres.FournisseursIds)
                {
                    queryParams.Add($"FournisseursIds={id}");
                }
            }

            // Ajouter les prix
            if (criteres.PrixMin.HasValue)
            {
                queryParams.Add($"PrixMin={criteres.PrixMin.Value}");
            }

            if (criteres.PrixMax.HasValue)
            {
                queryParams.Add($"PrixMax={criteres.PrixMax.Value}");
            }

            if (criteres.Top.HasValue)
            {
                queryParams.Add($"Top={criteres.Top.Value}");
            }

            // Construire l'URL
            var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
            var route = $"api/Articles{queryString}";

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ArticleDto>>(resultat)
                    ?? throw new FormatException($"Erreur de désérialisation: {route}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Votre session a expiré. Veuillez vous reconnecter.");
            }
            else
            {
                throw new Exception($"Erreur HTTP {response.StatusCode}: {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors du chargement des articles: {ex.Message}", ex);
        }
    }
    
    public async Task<ArticleDto> GetArticle(int id)
    {
        try
        {
            string route = $"api/articles/{id}";

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ArticleDto>(resultat)
                    ?? throw new FormatException($"Erreur de désérialisation: {route}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Votre session a expiré. Veuillez vous reconnecter.");
            }
            else
            {
                throw new Exception($"Erreur HTTP {response.StatusCode}: {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors du chargement des articles: {ex.Message}", ex);
        }
    }

    public async Task<OptionsFiltreArticleDto> GetFiltres()
    {
        try
        {
            string route = $"api/articles/filtres";

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OptionsFiltreArticleDto>(resultat)
                    ?? throw new FormatException($"Erreur de désérialisation: {route}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Votre session a expiré. Veuillez vous reconnecter.");
            }
            else
            {
                throw new Exception($"Erreur HTTP {response.StatusCode}: {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors du chargement des articles: {ex.Message}", ex);
        }
    }

    #endregion
}

public class LoginResponse
{
    [JsonProperty("accessToken")]
    public string? AccessToken { get; set; }

    [JsonProperty("refreshToken")]
    public string? RefreshToken { get; set; }
}
