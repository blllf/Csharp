using C_base01.workDemo.Currency;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace C_base01.workDemo.TestExchangeRate {
    public class ExchangeRate {
        private const string ACCESS_KEY = "ddde7430f32145b6b015cc6bd12177bd";
        private const string BASE_URL = "https://api.exchangerate.host/"; // ✅ 改为 HTTPS
        private const string ENDPOINT = "live";

        private static readonly HttpClient httpClient = new HttpClient();

        static ExchangeRate() {
            // 添加 User-Agent，伪装成浏览器
            //httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp-ExchangeRate-Service/1.0");
        }

        public static async Task Main(string[] args) {

            string url = $"{BASE_URL}{ENDPOINT}?access_key={ACCESS_KEY}&source=CNY";

            try {
                HttpResponseMessage response = await httpClient.GetAsync(url);

                // 检查状态码
                if (!response.IsSuccessStatusCode) {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"HTTP 错误 [{response.StatusCode}]: {errorContent}");
                    return;
                }

                string responseBody = await response.Content.ReadAsStringAsync();
                JObject exchangeRates = JObject.Parse(responseBody);

                Console.WriteLine("Live Currency Exchange Rates");

                long timestamp = (long)exchangeRates["timestamp"];
                DateTime timeStampDate = DateTimeOffset.FromUnixTimeSeconds(timestamp).DateTime;
                string formattedDate = timeStampDate.ToString("yyyy-MM-dd HH:mm:ss tt");

                string source = exchangeRates["source"].ToString();

                double usdToGbp = exchangeRates["quotes"].Value<double>("CNYMOP");

                Console.WriteLine($"1 {source} in GBP : {usdToGbp:F4} (Date: {formattedDate})");
                Console.WriteLine();

                // 注意：quotes 中的 key 是 "CNYGBP" 还是 "USDGBP"？取决于 source
                // 当前 source=USD，所以是 USDGBP
                /*if (exchangeRates["quotes"]?.TryGetValue("USDGBP", out var usdToGbpToken) == true) {
                    double usdToGbp = usdToGbpToken.Value<double>();
                    Console.WriteLine($"1 {source} in GBP : {usdToGbp:F4} (Date: {formattedDate})");
                }
                else {
                    Console.WriteLine("未找到 USDGBP 汇率数据。");
                }*/
            }
            catch (HttpRequestException e) {
                Console.WriteLine($"网络请求错误: {e.Message}");
                Console.WriteLine($"异常类型: {e.GetType().Name}");
                if (e.InnerException != null) {
                    Console.WriteLine($"内部异常: {e.InnerException.Message}");
                }
            }
            catch (Newtonsoft.Json.JsonException e) {
                Console.WriteLine($"JSON 解析错误: {e.Message}");
            }
            catch (Exception e) {
                Console.WriteLine($"未知错误: {e.Message}");
            }
        }
    }
}
