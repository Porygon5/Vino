using Newtonsoft.Json;
using System.DirectoryServices;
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

    public async Task LoadParametres()
    {
        FamillesArticles = await HttpClientService.Instance.GetFamillesArticles();
        Fournisseurs = await HttpClientService.Instance.GetFournisseurs();
    }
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
}
