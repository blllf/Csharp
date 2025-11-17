using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Dictionary {
    public class DictionaryDemo03 {
        static void Main(string[] args) {
            
        }

        private static void DictionaryMethod() {
            var users = new Dictionary<string, string>() {
                {"1001", "zhangsan" },
                {"1002", "lisi" },
                {"1003", "wangwu" },
                {"1004", null },
            };

            if (users.TryGetValue("1004", out string userName)) {
                Console.WriteLine($"找到用户：{userName}");
            }
        }
    }
}
