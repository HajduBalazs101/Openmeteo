using System.Globalization;

namespace Openmeteo;

public class VarosResponse
{
    public List<Varos>? results { get; set; }
}

public class Varos
{
    public string name { get; set; }
    public double latitude { get; set; }
    public double longitude { get; set; }
    public string country { get; set; }

    public string GetUrl()
    {
        string lat = latitude.ToString(CultureInfo.InvariantCulture);
        string lon = longitude.ToString(CultureInfo.InvariantCulture);
        return $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&hourly=temperature_2m,precipitation";
    }
}