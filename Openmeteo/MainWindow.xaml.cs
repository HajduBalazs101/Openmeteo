using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Openmeteo;
public partial class MainWindow : Window
{
    HttpClient client = new  HttpClient();

    private string hetnapos_url =
        "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m";
    
    public MainWindow()
    {
        InitializeComponent();
        LoadOpenMeteo();
    }

    private async void LoadOpenMeteo()
    {
        Hetnapos data = await HetnaposService.GetHetnapos(hetnapos_url);
        if (data != null)
        {
            List<string> napok = new List<string>();
            foreach (var d in data.hourly.time)
            {
                napok.Add(d.Split("T")[0]);
                ora.Items.Add(d.Split("T")[1]);
            }

            nap.ItemsSource = napok.Distinct().ToList();
            nap.SelectedIndex = 0;
            ora.SelectedIndex = 0;
        }

    }
}