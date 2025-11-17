using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// 自定义委托
// 1. 声明委托
public delegate void MyDelegate(string message);
namespace C_base01.Delegate {
    public class delegate1 {
        static void Main(string[] args) {

            // 3. 实例化委托并关联到ShowMessage方法
            var del = new MyDelegate(showMessage);
            del+=anotherMethod;
            // 4. 调用委托
            //del("hello world");
            //del("这条消息会发送给所有关联的方法");

            // Func委托
            Func<string, string> fn = getString;
            Console.WriteLine(fn("hello func"));

            //匿名方法
            Func<int, string> fn2 = delegate (int age) {
                return $"年龄是{age}";
            };
            Console.WriteLine(fn2(18));


            //Action委托 无返回值
            //Action<string> action = showMessage;
            //action("hello action");
        }

        // 2. 定义一个符合委托签名的方法
        static void showMessage(string message) {
            Console.WriteLine(message);
        }
        static void anotherMethod(string str) {
            Console.WriteLine(str);
        }
        static string getMessage() {
            return "hello world";
        }
        static string getString(string str) {
            return str;
        }
    }
}
