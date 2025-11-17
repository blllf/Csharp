using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace C_base03.ThreadDemo {
    public class ThreadProgram {

        private static readonly object LockObject = new object();
        static void Main(string[] args) {
            Console.WriteLine("主程序开始运行，线程ID: " + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine("按任意键启动多线程...");
            Console.ReadKey();

            var thread1 = new Thread(WorkMethod);
            var thread2 = new Thread(WorkMethod);
            var thread3 = new Thread(WorkMethod);

            // Start 方法的参数会传递给线程执行方法的 object 参数
            thread1.Start(new ThreadInfo() { Id = 100, Color = ConsoleColor.Red });
            thread2.Start(new ThreadInfo() { Id = 200, Color = ConsoleColor.Green });
            thread3.Start(new ThreadInfo() { Id = 300, Color = ConsoleColor.Yellow });

            // 等待所有线程完成
            thread1.Join();
            thread2.Join();
            thread3.Join();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("所有线程执行完毕，主程序结束。");
            Console.ResetColor();
            //Console.ReadKey();
        }

        public static void WorkMethod(object data) {
            // 将 data 转换为 ThreadInfo 类型并赋值给新变量 info
            if (data is ThreadInfo info) {
                for (int i = 0; i < 5; i++) {
                    lock (LockObject) {
                        Console.ForegroundColor = info.Color;
                        Console.WriteLine($"线程 {info.Id} 正在工作 。。。第 {i} 次操作，当前线程ID: {Thread.CurrentThread.ManagedThreadId}");
                        Console.ResetColor();

                        Thread.Sleep(1000);
                    }
                }
            }
        }
    }

    


    public class ThreadInfo {
        public int Id { get; set;}
        public ConsoleColor Color { get; set;}
    }
}
