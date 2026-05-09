using MauiApp8.Services;
using System.Diagnostics;
using System.Text;

namespace MauiApp8
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnFetchRatesClicked(object sender, EventArgs e)
        {
            using var client = new HttpClient();
            var currencyService = new CurrencyService(client);

            var codes = new List<string> { "usd", "eur", "gbp", "chf" };

            ResultLabel.Text = "Pobieranie danych...";
            var rates = await currencyService.GetMultipleRatesAsync(codes);

            var sb = new StringBuilder();
            foreach (var entry in rates)
            {
                string line = $"{entry.Key}: {entry.Value:F2} PLN";
                sb.AppendLine(line);

                Debug.WriteLine(line);
            }

            ResultLabel.Text = sb.ToString();
        }
    }
}
