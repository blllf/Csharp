using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Lambda {
    public class LambdaDemo01 {
        static void Main(string[] args) {

            //Lambda表达式
            /// 类似于委托匿名方法
            /// 语法：
            /// (参数列表) => {
            ///     函数体
            /// }
            // 注释 ctrl+k, ctrl+c | 取消注释 ctrl+k, ctrl+u
            //Func<int, int, string> fn = (a, b) => {
            //    return $"两数之和是：{a + b}";
            //};
            //Console.WriteLine(fn(1, 3));

            ////简化
            //Func<int, int, string> fn2 = (a, b) => $"两数之和是：{a + b}";
            //Console.WriteLine(fn(122, 3));

            //Action<int, int> action = (x, y) => Console.WriteLine(x + y);
            //action(1, 200);


            //使用 Lambda 表达式创建一个判断函数（委托），
            //并将其作为参数传递给 MyFilter 方法，实现动态过滤数组元素。这正是 C# 中函数式编程和委托的典型应用
            int[] nums = { 12, 3, 23, 443, 2, 43, 51, 13, 5 };
            List<int> list = MyFilter(nums, n => n > 10);
            foreach (var item in list) {
                Console.WriteLine("item: " + item);
            }

            //匿名类
            var user = new { id = 1, name = "张三" };


        }

        static List<int> MyFilter(int[] nums , Func<int , bool> fn) {
            List<int> result = new List<int>();
            foreach (var item in nums) {
                if (fn(item)) {
                    result.Add(item);
                }
            }
            return result;
        }
    }
}
