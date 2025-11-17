using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Base {
    public class StringDemo {
        static void Main(string[] args) {
            /*int x = 1;
            addOne(x);
            Console.WriteLine("{0}", x);*/
            int x = 1, y = 2;
            swap(x, y);
            Console.WriteLine("{0} {1}", x, y);
        }

        private static void addOne(int num) {
            num = num + 100;
            Console.WriteLine("{0}", num);
        }

        private static void swap(int x, int y) {
            int temp = x;
            x = y;
            y = temp;
            Console.WriteLine("{0} {1}", x, y);
        }

        private static void DateMethod() {
            var date1 = DateTime.UtcNow;
            var date2 = DateTime.Now;
            var date3 = DateTimeOffset.Now;
            // date1 => 2025/9/26 9:28:04, date2 => 2025/9/26 17:28:04, date3 => 2025/9/26 17:28:04 +08:00
            Console.WriteLine("date1 => {0}, date2 => {1}, date3 => {2}", date1, date2, date3);
        }

        private static void GenericDemo() {
            // 泛型的作用
            List<int> ListGeneric = new List<int> { 5, 9, 1, 4 };
            ArrayList ListNonGeneric = new ArrayList { 5, 9, 1, 4 };

            // 创建并启动了一个高性能计时器。
            Stopwatch s = Stopwatch.StartNew();
            ListGeneric.Sort();
            s.Stop();
            Console.WriteLine($"Generic Sort: {ListGeneric}  \n Time taken: {s.Elapsed.TotalMilliseconds}ms");

            Stopwatch s2 = Stopwatch.StartNew();
            ListNonGeneric.Sort();
            s2.Stop();
            Console.WriteLine($"Non-Generic Sort: {ListNonGeneric}  \n Time taken: {s2.Elapsed.TotalMilliseconds}ms");
            Console.ReadLine();
        }

        private static void StringBuilderDemo() {
            var ids = new List<string> { "1", "2", "3", "4", "5" };
            var queryString = string.Join("&", ids.Select(id => $"ids={Uri.EscapeDataString(id)}"));
            Console.WriteLine("url: {0}", queryString);
        }
    }
}
