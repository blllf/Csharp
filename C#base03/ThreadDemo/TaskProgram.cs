using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace C_base03.ThreadDemo {
    public class TaskProgram {

        private static readonly object lockObject = new object();
        static async Task Main(string[] args) {
            Console.WriteLine("主程序开始运行，主线程ID: " + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine("按任意键启动多个异步任务...");
            Console.ReadKey();

            // 创建多个任务
            var tasks = new List<Task>
            {
                RunWorkerAsync(1, ConsoleColor.Red),
                RunWorkerAsync(2, ConsoleColor.Green),
                RunWorkerAsync(3, ConsoleColor.Blue)
            };

            // 等待所有任务完成（并发执行）
            await Task.WhenAll(tasks);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("所有任务执行完毕，主程序结束。");
            Console.ResetColor();
            Console.ReadKey();
        }

        // 每个任务执行的方法
        static async Task RunWorkerAsync(int id, ConsoleColor color) {
            Random rand = new Random();

            for (int i = 1; i <= 5; i++) {
                // 锁定输出，避免颜色混乱
                lock (lockObject) {
                    Console.ForegroundColor = color;
                    Console.WriteLine($"任务 {id} 正在工作... 第 {i} 次操作，当前线程ID: {Thread.CurrentThread.ManagedThreadId}");
                    Console.ResetColor();
                }

                // 模拟异步耗时操作（不会阻塞线程）
                await Task.Delay(rand.Next(500, 1500));
            }
        }


    }
}
