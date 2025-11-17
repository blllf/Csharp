using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.ExtendedMethod {
    public class Program {
        static void Main(string[] args) {
            string str = "  alice ";
            string str1 = "hello";
            Console.WriteLine(str.MyIsNullOrWhiteSpace());
            Console.WriteLine(str1.MyReverse());
        }
    }
}
