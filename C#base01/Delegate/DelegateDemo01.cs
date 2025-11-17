using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Delegate {
    public class DelegateDemo01 {
        static void Main(string[] args) {
            Func<int, int, int> func = new Func<int, int, int>(Add);
            var result = func.Invoke(1, 100);
            Console.WriteLine("相加结果：{0}", result);

            var result2 = Calculate(func, 10, 100);
            Console.WriteLine("相加结果：{0}", result2);
        }

        public static int Calculate(Func<int, int, int> calculator, int x, int y) {
            return calculator.Invoke(x, y);
        }

        public static int Add(int a, int b) {
            return a + b;
        }
    }
}
