using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using VinoTransverse.Dto;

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


    public List<FamilleArticleDto>? FamillesArticles;
    public List<FournisseurDto>? Fournisseurs;
    public List<ClientDto>? Clients;


    // charge les listes de paramètres
    public async Task LoadParametres()
    {
        FamillesArticles = await HttpClientService.Instance.GetFamillesArticles();
        Fournisseurs = await HttpClientService.Instance.GetFournisseurs();
        Clients = await HttpClientService.Instance.GetClients();
    }

    #region Articles
    //Recupère la liste des articles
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

    //crée un nouvel article
    public async Task<ArticleDto> CreateArticle(ArticleDto article)
    {
        string route = $"Articles";
        var jsonContent = JsonConvert.SerializeObject(article);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PostAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ArticleDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //modifie un article
    public async Task<ArticleDto> UpdateArticle(ArticleDto article)
    {
        string route = $"Articles/{article.Id}";
        var jsonContent = JsonConvert.SerializeObject(article);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PutAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ArticleDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    // supprime un article
    public async Task DeleteArticle(int articleId)
    {
        string route = $"Articles/{articleId}";
        var response = await Client.DeleteAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.ReasonPhrase);
        }
    }
    #endregion

    #region Familles Articles
    //recupère la liste des familles d'articles
    public async Task<List<FamilleArticleDto>> GetFamillesArticles()
    {
        string route = $"FamilleArticles";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<FamilleArticleDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //crée une nouvelle famille d'articles
    public async Task<FamilleArticleDto> CreateFamilleArticle(FamilleArticleDto familleArticle)
    {
        string route = $"FamilleArticles";
        var jsonContent = JsonConvert.SerializeObject(familleArticle);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PostAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            FamillesArticles = await GetFamillesArticles();
            return JsonConvert.DeserializeObject<FamilleArticleDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //modifie une famille d'articles
    public async Task<FamilleArticleDto> UpdateFamilleArticle(FamilleArticleDto familleArticle)
    {
        string route = $"FamilleArticles/{familleArticle.Id}";
        var jsonContent = JsonConvert.SerializeObject(familleArticle);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PutAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            FamillesArticles = await GetFamillesArticles();
            return JsonConvert.DeserializeObject<FamilleArticleDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //supprime une famille d'articles
    public async Task DeleteFamilleArticle(int familleArticleId)
    {
        string route = $"FamilleArticles/{familleArticleId}";
        var response = await Client.DeleteAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.ReasonPhrase);
        }
        FamillesArticles = await GetFamillesArticles();
    }
    #endregion

    #region Fournisseurs
    //recupère la liste des fournisseurs
    public async Task<List<FournisseurDto>> GetFournisseurs()
    {
        string route = $"Fournisseurs";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<FournisseurDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //crée un nouveau fournisseur
    public async Task<FournisseurDto> CreateFournisseur(FournisseurDto fournisseur)
    {
        string route = $"Fournisseurs";
        var jsonContent = JsonConvert.SerializeObject(fournisseur);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PostAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            Fournisseurs = await GetFournisseurs();
            return JsonConvert.DeserializeObject<FournisseurDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //modifie un fournisseur
    public async Task<FournisseurDto> UpdateFournisseur(FournisseurDto fournisseur)
    {
        string route = $"Fournisseurs/{fournisseur.Id}";
        var jsonContent = JsonConvert.SerializeObject(fournisseur);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PutAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            Fournisseurs = await GetFournisseurs();
            return JsonConvert.DeserializeObject<FournisseurDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //supprime un fournisseur
    public async Task DeleteFournisseur(int fournisseurId)
    {
        string route = $"Fournisseurs/{fournisseurId}";
        var response = await Client.DeleteAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.ReasonPhrase);
        }
        Fournisseurs = await GetFournisseurs();

    }
    #endregion

    #region Inventaire
    //Recupère la liste des inventaires
    public async Task<List<InventaireDto>> GetInventaires()
    {
        string route = $"Inventaires";
        var response = await Client.GetAsync(route);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<InventaireDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //crée un nouvel inventaire
    public async Task<InventaireDto> CreateInventaire(InventaireDto inventaire)
    {
        string route = $"Inventaires";
        var jsonContent = JsonConvert.SerializeObject(inventaire);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PostAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<InventaireDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //modifie un inventaire
    public async Task<InventaireDto> UpdateInventaire(InventaireDto inventaire)
    {
        string route = $"Inventaires/{inventaire.Id}";
        var jsonContent = JsonConvert.SerializeObject(inventaire);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PutAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<InventaireDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    //supprime un inventaire
    public async Task DeleteInventaire(int inventaireId)
    {
        string route = $"Inventaires/{inventaireId}";
        var response = await Client.DeleteAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.ReasonPhrase);
        }
    }
    #endregion

    #region Login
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

        // Gestion des erreurs avec lecture du message de l'API
        var errorContent = await response.Content.ReadAsStringAsync();
        
        // Si l'API renvoie un message, l'utiliser, sinon utiliser le ReasonPhrase
        if (!string.IsNullOrWhiteSpace(errorContent) && errorContent.Length < 200)
        {
            // Nettoyer les guillemets si c'est juste une string JSON
            errorContent = errorContent.Trim('\"');
            throw new Exception(errorContent);
        }
        
        throw new Exception($"Echec connexion : {response.ReasonPhrase}");
    }
    public void Logout()
    {
        // On retire le token des headers
        Client.DefaultRequestHeaders.Authorization = null;
    }

    // -- FIN PARTIE LOGIN --

    #endregion

    #region Clients
    // -- PARTIE CLIENTS --
    public async Task<List<ClientDto>> GetClients()
    {
        string route = $"Clients";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ClientDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    public async Task<ClientDto> CreateClient(ClientDto client)
    {
        string route = $"Clients";
        var jsonContent = JsonConvert.SerializeObject(client);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PostAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ClientDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    public async Task<ClientDto> UpdateClient(ClientDto client)
    {
        string route = $"Clients/{client.Id}";
        var jsonContent = JsonConvert.SerializeObject(client);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var response = await Client.PutAsync(route, content);
        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ClientDto>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    public async Task DeleteClient(int clientId)
    {
        string route = $"Clients/{clientId}";
        var response = await Client.DeleteAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.ReasonPhrase);
        }
    }
    #endregion

    #region CommandesFournisseur
    // -- PARTIE COMMANDES FOURNISSEUR --
    public async Task<List<CommandeFournisseurDto>> GetCommandesFournisseur()
    {
        string route = $"CommandeFournisseurs";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<CommandeFournisseurDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    public async Task<CommandeFournisseurDto> PostCommandeFournisseur(CommandeFournisseurDto commande)
    {
        string route = "CommandeFournisseurs";
        var jsonContent = JsonConvert.SerializeObject(commande);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await Client.PostAsync(route, content);

        if (response.IsSuccessStatusCode)
        {
            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<CommandeFournisseurDto>(resultJson)
                ?? throw new FormatException($"Erreur de format lors de la création");
        }

        var errorContent = await response.Content.ReadAsStringAsync();
        throw new Exception($"Erreur création commande : {errorContent}");
    }

    public async Task PostCommandeFournisseurEntity(VinoModel.Entities.CommandeFournisseur commande)
    {
        string route = "CommandeFournisseurs";
        var jsonContent = JsonConvert.SerializeObject(commande);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await Client.PostAsync(route, content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur création commande : {errorContent}");
        }
    }

    public async Task PutCommandeFournisseur(int id, CommandeFournisseurDto commande)
    {
        string route = $"CommandeFournisseurs/{id}";
        var jsonContent = JsonConvert.SerializeObject(commande);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await Client.PutAsync(route, content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur modification commande : {errorContent}");
        }
    }

    public async Task DeleteCommandeFournisseur(int id)
    {
        string route = $"CommandeFournisseurs/{id}";
        var response = await Client.DeleteAsync(route);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur suppression commande : {errorContent}");
        }
    }
    #endregion

    #region CommandesClient
    // -- PARTIE COMMANDES CLIENT --
    public async Task<List<CommandeClientDto>> GetCommandesClient()
    {
        string route = $"CommandeClients";
        var response = await Client.GetAsync(route);

        if (response.IsSuccessStatusCode)
        {
            string resultat = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<CommandeClientDto>>(resultat)
                ?? throw new FormatException($"Erreur Http : {route}");
        }
        throw new Exception(response.ReasonPhrase);
    }

    public async Task<CommandeClientDto> PostCommandeClient(CommandeClientDto commande)
    {
        string route = "CommandeClients";
        var jsonContent = JsonConvert.SerializeObject(commande);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await Client.PostAsync(route, content);

        if (response.IsSuccessStatusCode)
        {
            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<CommandeClientDto>(resultJson)
                ?? throw new FormatException($"Erreur de format lors de la création");
        }

        var errorContent = await response.Content.ReadAsStringAsync();
        throw new Exception($"Erreur création commande : {errorContent}");
    }

    public async Task PutCommandeClient(int id, CommandeClientDto commande)
    {
        string route = $"CommandeClients/{id}";
        var jsonContent = JsonConvert.SerializeObject(commande);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await Client.PutAsync(route, content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur modification commande : {errorContent}");
        }
    }

    public async Task DeleteCommandeClient(int id)
    {
        string route = $"CommandeClients/{id}";
        var response = await Client.DeleteAsync(route);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur suppression commande : {errorContent}");
        }
    }
    #endregion
}
