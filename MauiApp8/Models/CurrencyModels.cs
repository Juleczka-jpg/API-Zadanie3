using System.Text.Json.Serialization;

namespace MauiApp8.Models
{
    public class ExchangeRate
    {
        [JsonPropertyName("mid")]
        public double Mid { get; set; }
    }

    public class NbpRateResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("rates")]
        public List<ExchangeRate> Rates { get; set; }
    }

}
