using System.Net.Http.Json;
using MauiApp8.Models;

namespace MauiApp8.Services
{

        public class CurrencyService
        {
            private readonly HttpClient _client;

            public CurrencyService(HttpClient client)
            {
                _client = client;
            }

            public async Task<double> GetRateAsync(string code)
            {
                try
                {
                    string url = $"https://api.nbp.pl/api/exchangerates/rates/a/{code.ToLower()}/?format=json";
                    var response = await _client.GetFromJsonAsync<NbpRateResponse>(url);
                    return response?.Rates?[0].Mid ?? 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Błąd (pobieranie {code}): {ex.Message}");
                    return 0;
                }
            }

            public async Task<Dictionary<string, double>> GetMultipleRatesAsync(List<string> codes)
            {
                var results = new Dictionary<string, double>();

                foreach (var code in codes)
                {
                    double rate = await GetRateAsync(code);
                    results[code.ToUpper()] = rate;
                }

                return results;
            }
        }
    }

