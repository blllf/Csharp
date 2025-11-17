using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.ExtendedMethod {
    internal class Extended01 {
        static void Main(string[] args) {
            //List<int> nums = new List<int>();
            var nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            IEnumerable<int> enumerable = nums.Where(n => n % 2 == 0);
            foreach (var item in enumerable) {
                Console.WriteLine(item);
            }
        }


    }
}
