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

    public async Task<List<ArticleDto>> GetArticles(int? top = null)
    {
        try
        {
            string route = !top.HasValue && !(top > 0)
                ? "api/articles"
                : $"api/articles?top={top}";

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
  
    private void EnsureAuthorization()
    {
        if (!_authService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("Vous devez être connecté pour accéder à cette ressource.");
        }
    }
}

public class LoginResponse
{
    [JsonProperty("accessToken")]
    public string? AccessToken { get; set; }

    [JsonProperty("refreshToken")]
    public string? RefreshToken { get; set; }
}
