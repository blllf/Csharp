using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace C_base01.workDemo.Currency {
    public class ExchangeRateService {

        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://api.exchangerate-api.com/v4/latest/MOP";

        public ExchangeRateService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<(bool Success, decimal Date, string ErrorMessage)> GetMopToCnyRateAsync() {
            try {
                var response = await _httpClient.GetAsync(ApiUrl);

                var jsonContent = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions {
                    PropertyNameCaseInsensitive = true
                };

                var rateResponse = JsonSerializer.Deserialize<ExchangeRateResponse>(jsonContent, options);

                Console.WriteLine(rateResponse);

                return (true, 0, "test");
            }
            catch(Exception ex) {
                return (false, 0, ex.Message);
            }
        }

    }
}
