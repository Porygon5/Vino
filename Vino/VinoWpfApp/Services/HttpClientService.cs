using Newtonsoft.Json;
using VinoTransverse.Dto;
using VinoWpfApp.Services;

namespace Nimbus2025Wpf.Services;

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
}
