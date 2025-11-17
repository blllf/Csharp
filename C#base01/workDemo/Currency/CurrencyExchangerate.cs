using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace C_base01.workDemo.Currency {

    public class CurrencyExchangerate {

        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ApiKey = "CNY";    //MOP
        private const string ApiUrl = "https://api.exchangerate-api.com/v4/latest/" + ApiKey;

        public static async Task Main(string[] args) {
                
            try {
                var response = await _httpClient.GetAsync(ApiUrl);

                var jsonContent = await response.Content.ReadAsStringAsync();
                 
                var options = new JsonSerializerOptions {
                    PropertyNameCaseInsensitive = true  // 属性名不区分大小写
                };  

                var rateResponse = JsonSerializer.Deserialize<ExchangeRateResponse>(jsonContent, options);

                Console.WriteLine(rateResponse);
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally {
                _httpClient.Dispose();
            }
        }
    }
}
