using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using NuGet.Common;
using System.Net;
using System.Text;
using VinoModel.Entities;
using VinoTransverse.Dto;

namespace VinoWebApp.Services;

public class HttpClientService
{
    private readonly HttpClient _httpClient;
    private CustomAuthenticationStateProvider _authStateProvider;

    public HttpClientService(HttpClient httpClient, CustomAuthenticationStateProvider AuthStateProvider)
    {
        _httpClient = httpClient;
        _authStateProvider = AuthStateProvider;
        // BaseAddress est déjà configuré dans Program.cs
        if (!_httpClient.DefaultRequestHeaders.Contains("Accept"))
        {
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }
    }

    #region Authentication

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

    #region Panier

    public async Task AjouterArticlePanier(PanierDetailDto panierDetail)
    {
        try
        {
            string route = $"api/PanierDetails";

            var jsonPayload = JsonConvert.SerializeObject(panierDetail);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsync(route, content);
            if (response.IsSuccessStatusCode)
            {
                return;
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
            throw new Exception($"Erreur lors de l'ajout de l'article au panier: {ex.Message}", ex);
        }
    }

    public async Task<List<PanierDetailDto>> GetPanierDetails()
    {
        try
        {
            string route = $"api/PanierDetails";
            string? token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }
            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            int? clientId = _authStateProvider.GetUserIdFromToken(token);

            if (clientId == null)
            {
                return new List<PanierDetailDto>();
            }
            else
            {
                route += $"?ClientId={clientId}";
            }

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<PanierDetailDto>>(resultat)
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
            throw new Exception($"Erreur lors du chargement des détails du panier: {ex.Message}", ex);
        }
    }

    public async Task ModifierPanierDetail(PanierDetailDto panierDetail)
    {
        try
        {
            string route = $"api/PanierDetails/{panierDetail.ClientId}/{panierDetail.ArticleId}";

            var token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var jsonPayload = JsonConvert.SerializeObject(panierDetail);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(route, content);
            
            if (response.IsSuccessStatusCode)
            {
                return;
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
            throw new Exception($"Erreur lors de la modification du panier: {ex.Message}", ex);
        }
    }

    public async Task SupprimerPanierDetail(int clientId, int articleId)
    {
        try
        {
            string route = $"api/PanierDetails/{clientId}/{articleId}";

            var token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync(route);
            
            if (response.IsSuccessStatusCode)
            {
                return;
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
            throw new Exception($"Erreur lors de la suppression du panier: {ex.Message}", ex);
        }
    }

    #endregion

    #region Client

    public async Task<ClientDto> GetClientConnecte()
    {
        try
        {
            var token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var ClientId = _authStateProvider.GetUserIdFromToken(token);

            if (!ClientId.HasValue)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            string route = $"api/clients/{ClientId}";

            var response = await _httpClient.GetAsync(route);

            if (response.IsSuccessStatusCode)
            {
                string resultat = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ClientDto>(resultat)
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

    public async Task ModifierClient(ClientDto client)
    {
        try
        {
            var token = await _authStateProvider.GetTokenAsync();

            if (token == null)
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            string route = $"api/clients/{client.Id}";

            var json = JsonConvert.SerializeObject(client);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(route, content);

            if (response.IsSuccessStatusCode)
            {
                return;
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

    public async Task CreerCommande(CommandeClientDto commande)
    {
        try
        {
            var token = await _authStateProvider.GetTokenAsync();

            if (string.IsNullOrEmpty(token))
            {
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            string route = "api/CommandeClients";

            var json = JsonConvert.SerializeObject(commande);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(route, content);

            if (response.IsSuccessStatusCode)
            {
                return;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException("Votre session a expiré. Veuillez vous reconnecter.");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur lors de la création de la commande ({response.StatusCode}): {errorContent}");
        }
        catch (UnauthorizedAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new Exception($"Échec de la validation de la commande : {ex.Message}", ex);
        }
    }
    #endregion

}
