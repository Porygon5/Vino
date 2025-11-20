using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace VinoWpfApp.Services;

class HttpClientService : HttpClientBase
{
    #region Singleton

    //constructeur private => singleton (on ne peut plus instancier la classe de l'extérieur)
    private HttpClientService() { }

    //Singleton
    private static HttpClientService? instance;
    public static HttpClientService Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new HttpClientService();
            }
            return instance;
        }
    }
    #endregion
    public async Task<List<ArticleDto>> GetArticles()
    {
        string route = $"Articles";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ArticleDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    // -- PARTIE LOGIN --
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        string route = "Auth/login";

        // 1. Sérialisation des identifiants en JSON
        var jsonContent = JsonConvert.SerializeObject(request);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        // 2. Envoi de la requête POST
        var response = await Client.PostAsync(route, content);

        if (response.IsSuccessStatusCode)
        {
            var resultJson = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonConvert.DeserializeObject<LoginResponseDto>(resultJson)
                                ?? throw new FormatException($"Erreur de format lors du login");

            // 3. On injecte le Token dans le client HTTP pour les futures requêtes
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", loginResponse.Token);

            return loginResponse;
        }

        // Gestion basique des erreurs
        throw new Exception($"Echec connexion : {response.ReasonPhrase}");
    }
    public void Logout()
    {
        // On retire le token des headers
        Client.DefaultRequestHeaders.Authorization = null;
    }

    // -- FIN PARTIE LOGIN --
}
