using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Delegate {
    // 委托回调
    public class DelegateDemo02 {
        // 定义委托
        public delegate void OperationCompleteCallback(string result, bool success);
        static void Main(string[] args) {
            Console.WriteLine("开始执行异步操作...");

            var test = "";

            MockAsyncOperation(test, OnOperationComplete);

            Console.WriteLine("异步操作已启动，继续执行其他任务...");

            // 保持主线程运行，等待回调
            Console.ReadLine();
        }

        // 回调处理方法
        public static void OnOperationComplete(string result, bool success) {
            if (success) {
                Console.WriteLine($"操作成功完成: {result}");
            }
            else {
                Console.WriteLine($"操作失败: {result}");
            }
        }

        // 模拟异步操作，接受回调委托作为参数
        public static async void MockAsyncOperation(string data, OperationCompleteCallback callback) {
            try {
                await Task.Delay(2000);

                if (string.IsNullOrEmpty(data)) {
                    throw new ArgumentNullException("data 不能为null");
                }

                // 处理数据
                string processedData = $"处理后的数据: {data.ToUpper()}";

                // 通过回调通知调用方操作完成
                callback(processedData, true);

            }
            catch(Exception ex) {
                // 处理异常
                callback($"错误: {ex.Message}", false);
            }

        }
    }
}
