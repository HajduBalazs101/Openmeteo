using System.Windows;
using System.Windows.Controls;

namespace Openmeteo;

public partial class MainWindow : Window
{
    public Hetnapos? data = null;
    public Hetnapos? bpData = null;

    private string miskolc_url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation";
    private string budapest_url = "https://api.open-meteo.com/v1/forecast?latitude=47.4984&longitude=19.0404&hourly=temperature_2m,precipitation";
    private string london_url = "https://api.open-meteo.com/v1/forecast?latitude=51.5085&longitude=-0.1257&hourly=temperature_2m,precipitation";
    private string paris_url = "https://api.open-meteo.com/v1/forecast?latitude=48.8534&longitude=2.3488&hourly=temperature_2m,precipitation";
    private string munchen_url = "https://api.open-meteo.com/v1/forecast?latitude=48.1374&longitude=11.5755&hourly=temperature_2m,precipitation";

    public MainWindow()
    {
        InitializeComponent();
        varos.ItemsSource = new List<string> { "Miskolc", "Budapest", "London", "Paris", "München" };
        varos.SelectedIndex = 0;
    }

    private async void LoadOpenMeteo(string url)
    {
        data = await HetnaposService.GetHetnapos(url);
        if (bpData == null)
        {
            bpData = await HetnaposService.GetHetnapos(budapest_url);
        }

        if (data != null)
        {
            List<string> napok = new List<string>();
            ora.Items.Clear();

            foreach (var d in data.hourly.time)
            {
                napok.Add(d.Split("T")[0]);
                ora.Items.Add(d.Split("T")[1]);
            }

            nap.ItemsSource = napok.Distinct().ToList();
            nap.SelectedIndex = 0;
            ora.SelectedIndex = 0;
            GetHo();
        }
    }

    private void GetHo()
    {
        try
        {
            if (data != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                double kivalasztottHo = data.hourly.temperature_2m[index];

                fok.Content = kivalasztottHo + "C";
                csap.Content = data.hourly.precipitation[index] + "mm";

                int napKezdet = nap.SelectedIndex * 24;
                var napiHomersekletek = data.hourly.temperature_2m.Skip(napKezdet).Take(24);
                var napiCsapadekok = data.hourly.precipitation.Skip(napKezdet).Take(24);

                napiAtlag.Content = $"{varos.SelectedItem} napi átlag: {Math.Round(napiHomersekletek.Average(), 1)} °C";
                napiCsap.Content = $"{varos.SelectedItem} napi össz. csapadék: {Math.Round(napiCsapadekok.Sum(), 1)} mm";

                if (bpData != null)
                {
                    double bpHo = bpData.hourly.temperature_2m[index];
                    double diff = Math.Round(kivalasztottHo - bpHo, 1);

                    bpFok.Content = $"Budapest ugyanekkor: {bpHo} °C";
                    kulonbseg.Content = $"Különbség ({varos.SelectedItem} - BP): {diff} °C";
                }
            }
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    private void Varos_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (varos.SelectedItem == null) return;

        string valasztott = varos.SelectedItem.ToString()!;
        string url = valasztott switch
        {
            "Miskolc" => miskolc_url,
            "Budapest" => budapest_url,
            "London" => london_url,
            "Paris" => paris_url,
            "München" => munchen_url,
            _ => miskolc_url
        };

        LoadOpenMeteo(url);
    }

    private void Nap_OnSelectionChanged(object sender, SelectionChangedEventArgs e) => GetHo();
    private void Ora_OnSelectionChanged(object sender, SelectionChangedEventArgs e) => GetHo();
}