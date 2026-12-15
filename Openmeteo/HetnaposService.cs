using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Openmeteo;

public class HetnaposService
{
    private static HttpClient Client = new HttpClient();

    public static async Task<Hetnapos?> GetHetnapos(string url)
    {
        try
        {
            Hetnapos? data = await Client.GetFromJsonAsync<Hetnapos>(url);
            return data;
        }
        catch (OperationCanceledException e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}