using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace C_base01.workDemo.Currency2 {
    public class CurrencyFrankfurter {

        private static readonly HttpClient httpClient = new HttpClient();
        private const string ApiUrl = "https://api.frankfurter.app/latest?from=EUR&to=CNY";
        public static async Task Main(string[] args) {

            try {
                var response = await httpClient.GetAsync(ApiUrl);
                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions {
                    PropertyNameCaseInsensitive = true
                };
                var rateResponse = JsonSerializer.Deserialize<FrankfurterResponse>(content, options);

                var result = new FrankfurterResponse {
                    Base = rateResponse.Base,
                    Date = rateResponse.Date,
                    Rates = rateResponse.Rates
                };

                Console.WriteLine(result);
            }
            catch (Exception ex){
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally {
                httpClient.Dispose();
            }
        }
    }
}
