using openmeteowpf.Model;
using openmeteowpf.Services;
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

namespace openmeteowpf
{
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation&timezone=auto";

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnaposurl);

            if (hetnapos != null)
            {
                List<string> napok = new List<string>();
                List<string> orak = new List<string>();

                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    orak.Add(d.Split("T")[1]);
                }

                nap.ItemsSource = napok.Distinct().ToList();
                ora.ItemsSource = orak.Distinct().ToList();

                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private void GetHo()
        {
            if (hetnapos != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                int index = ora.SelectedIndex + (nap.SelectedIndex * 24);
                fok.Content = hetnapos.hourly.temperature_2m[index] + " °C";
                csap.Content = hetnapos.hourly.precipitation[index] + " mm";

                var napiFokok = hetnapos.hourly.temperature_2m.Skip(nap.SelectedIndex * 24).Take(24).ToList();
                datum.Content = nap.SelectedItem;
                minimum.Content = $"Minimum: {napiFokok.Min():0.#} °C";
                maximum.Content = $"Maximum: {napiFokok.Max():0.#} °C";
                atlag.Content = $"Átlaghőmérséklet: {napiFokok.Average():0.#} °C";
                double napiCsapadek = hetnapos.hourly.precipitation.Skip(nap.SelectedIndex * 24).Take(24).Sum();
                osszeg.Content = $"Napi csapadék: {napiCsapadek:0.#} mm";
            }
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }
    }
}