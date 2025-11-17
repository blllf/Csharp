using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.workDemo.Currency2 {

    // 定义响应模型
    public class FrankfurterResponse {
        public string Base { get; set; }
        public DateTime Date { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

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
