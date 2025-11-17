using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.workDemo.Span {
    public class SpanDemo01 {
        static void Main(string[] args) {
            string text = "hello world";
          

            var stopwatch = Stopwatch.StartNew();
            long memoryBefore = GC.GetTotalMemory(false);
            for (int i = 0; i < 1000000; i++) {
                // 传统方式：每次 Substring 都分配新字符串
                string part1 = text.Substring(0, 5); 
                string part2 = text.Substring(6, 5); 
            }
            stopwatch.Stop();
            long memoryAfter = GC.GetTotalMemory(false);
            Console.WriteLine($"内存变化: {(memoryAfter - memoryBefore)} byte");
            Console.WriteLine($"Substring 方式耗时: {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();
            ReadOnlySpan<char> span = text.AsSpan();
            long memoryBefore2 = GC.GetTotalMemory(false);
            for (int i = 0; i < 1000000; i++) {
                // 使用 Span：零分配
                ReadOnlySpan<char> part1Span = span.Slice(0, 5);
                ReadOnlySpan<char> part2Span = span.Slice(6, 5);
            }
            long memoryAfter2 = GC.GetTotalMemory(false);
            Console.WriteLine($"内存变化: {(memoryAfter2 - memoryBefore2)} byte");
            Console.WriteLine($"Span 方式耗时: {stopwatch.ElapsedMilliseconds} ms");

            Console.ReadLine();
        }

        private static void NewMethod() {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // 将数组arr转换为Span<int>类型; 创建一个指向原数组内存的轻量级视图，不进行额外的内存分配。
            Span<int> span = arr.AsSpan();
            // 获取子范围
            var span1 = span.Slice(2, 5);

            Console.WriteLine("{0},{1},{2},{3},{4}", span1[0], span1[1], span1[2], span1[3], span1[4]);

            span1[0] = 99;

            Console.WriteLine("修改后：{0},{1},{2},{3},{4}", span1[0], span1[1], span1[2], span1[3], span1[4]);

            Console.ReadLine();
        }
    }
}
