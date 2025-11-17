using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Base.Time {
    public class DateTimeDemo01 {
        static void Main(string[] args) {
            // 获取当前 Unix 时间戳（秒）
            long seconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Console.WriteLine($"秒级时间戳: {seconds}");

            // 获取当前 Unix 时间戳（毫秒）
            long milliseconds = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            Console.WriteLine($"毫秒级时间戳: {milliseconds}");

            // 转换回来
            DateTime dt = DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
            Console.WriteLine($"转换回 UTC 时间: {dt}");
        }
    }
}
