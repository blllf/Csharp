using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Dictionary {
    public class DictionaryDemo01 {
        static void Main(string[] args) {
            CreatateDictionary();
        }

        public static void CreatateDictionary() {
            var numbers = new Dictionary<int, string>();
            numbers.Add(1, "one");
            numbers.Add(2, "two");
            numbers.Add(3, "three");
            foreach (var item in numbers) {
                Console.WriteLine("Key: {0}, Value: {1}" , item.Key, item.Value);
            }

            /*var cities = new Dictionary<string, string>() {
                {"UK", "London, Manchester, Birmingham"},
                {"USA", "Chicago, New York, Washington"},
                {"India", "Mumbai, New Delhi, Pune"}
            };
            foreach (var kvp in cities)
                Console.WriteLine("Key: {0}, Value: {1}", kvp.Key, kvp.Value);*/

            // 访问字典
            Console.WriteLine(numbers[1]);

            if (numbers.ContainsKey(2)) {
                Console.WriteLine(numbers[2]);
            }

            if (numbers.TryGetValue(3, out var result)) {
                Console.WriteLine("Key 3 Value: " + result);
            }

            // 更新字典
            numbers[1] = "one one";
            Console.WriteLine(numbers[1]);
            if (numbers.ContainsKey(2)) {
                numbers[2] = "two two";
                Console.WriteLine("Value: {0}", numbers[2]);
            }

            // 删除字典
            numbers.Remove(1);
            foreach (var item in numbers) {
                Console.WriteLine("Key: {0}, Value: {1}", item.Key, item.Value);
            }

            numbers.Clear();
            if (numbers.Count == 0) {
                Console.WriteLine("字典已清空");
            }



        }
    }
}
