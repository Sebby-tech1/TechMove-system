using System.Text.Json;

namespace TechMove.Web.Services

{
    public class CurrencyService
    {
        
            private readonly HttpClient _httpClient;
            private readonly ILogger<CurrencyService> _logger;

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
            {
                _httpClient = httpClient;
                _logger = logger;
            }

            public async Task<decimal> GetUsdToZar()
            {
                var response = await _httpClient.GetStringAsync(
                    "https://open.er-api.com/v6/latest/USD");

                using JsonDocument doc =
                    JsonDocument.Parse(response);

                decimal rate = 
                    doc.RootElement
                    .GetProperty("rates")
                    .GetProperty("ZAR")
                    .GetDecimal();

                return rate;
            }
        }

    }

