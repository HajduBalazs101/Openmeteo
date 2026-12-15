using System.Net.Http;
using System.Net.Http.Json;

namespace Openmeteo;

public class VarosService
{
    private static HttpClient Client = new HttpClient();

    public static async Task<Varos?> GetVaros(string nev)
    {
        string url = $"https://geocoding-api.open-meteo.com/v1/search?name={nev}&count=1&language=hu";
        VarosResponse? response = await Client.GetFromJsonAsync<VarosResponse>(url);
        return response?.results?.FirstOrDefault();
    }
}