using System.Windows;
using System.Windows.Controls;

namespace Openmeteo;

public partial class MainWindow : Window
{
    public Hetnapos? data = null;
    public Hetnapos? bpData = null;

    private string budapest_url = "https://api.open-meteo.com/v1/forecast?latitude=47.4984&longitude=19.0404&hourly=temperature_2m,precipitation";

    public MainWindow()
    {
        InitializeComponent();
        Kereses("Miskolc");
    }

    private async void Kereses(string varosNev)
    {
        Varos? talalt = await VarosService.GetVaros(varosNev);
        if (talalt != null)
        {
            helyszinLabel.Content = $"{talalt.name} ({talalt.country})";
            LoadOpenMeteo(talalt.GetUrl());
        }
        else
        {
            MessageBox.Show("Nem található ilyen város!");
        }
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

    private void Kereses_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(varosInput.Text))
        {
            Kereses(varosInput.Text.Trim());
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

                napiAtlag.Content = $"Napi átlag: {Math.Round(napiHomersekletek.Average(), 1)} °C";
                napiCsap.Content = $"Napi össz. csapadék: {Math.Round(napiCsapadekok.Sum(), 1)} mm";

                if (bpData != null)
                {
                    double bpHo = bpData.hourly.temperature_2m[index];
                    double diff = Math.Round(kivalasztottHo - bpHo, 1);

                    bpFok.Content = $"Budapest ugyanekkor: {bpHo} °C";
                    kulonbseg.Content = $"Különbség: {diff} °C";
                }
            }
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    private void Nap_OnSelectionChanged(object sender, SelectionChangedEventArgs e) => GetHo();
    private void Ora_OnSelectionChanged(object sender, SelectionChangedEventArgs e) => GetHo();
}