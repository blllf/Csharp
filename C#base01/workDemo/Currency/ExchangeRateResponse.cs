using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.workDemo.Currency {
    /// <summary>
    /// API 返回的汇率响应模型
    /// </summary>
    public class ExchangeRateResponse {
        /// <summary>
        /// 基准货币（如 MOP）
        /// </summary>
        public string Base { get; set; }

        /// <summary>
        /// 汇率字典，键为货币代码，值为兑基准货币的汇率
        /// </summary>
        public Dictionary<string, decimal> Rates { get; set; } 

        /// <summary>
        /// 汇率更新时间（Unix 时间戳或 ISO 格式）
        /// </summary>
        public DateTimeOffset Date { get; set; }

        public override string ToString() {
            var sb = new StringBuilder();
            sb.AppendLine($"Base: {Base}");
            sb.AppendLine($"Date: {Date}");
            sb.AppendLine("Rates:");
            if (Rates != null) {
                foreach (var rate in Rates) {
                    sb.AppendLine($"  {rate.Key}: {rate.Value}");
                }
            }
            return sb.ToString();
        }
    }
}
