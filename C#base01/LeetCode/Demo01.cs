using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.LeetCode {
    public class Demo01 {
        static void Main(string[] args) {
            /*var str = "hello";
            var result = CountCharacter(str);
            foreach (var item in result) {
                Console.WriteLine($"{item.Key}, {item.Value}");
            }*/

            /*var result = IsPalindrome("abbbba");
            Console.WriteLine(result);*/

            var c = FirstNoneRepeateChar("what is your name");
            Console.WriteLine("不重复的字符：" + c);
        }

        // 统计字符出现次数（区分大小写）
        public static Dictionary<char, int> CountCharacter(string str) {
            var dict = new Dictionary<char, int>();
            if (string.IsNullOrEmpty(str)) {
                return dict;
            }
            foreach (var item in str) {
                if (dict.ContainsKey(item)) {
                    dict[item]++;
                }
                else {
                    dict[item] = 1;
                }
            }
            return dict;
        }

        // 判断是否为回文字符串
        public static bool IsPalindrome(string str)
        {
            if (string.IsNullOrEmpty(str)) {
                return false;
            }
            str = str.ToLower();
            int left = 0;
            int right = str.Length - 1;
            while (left < right) {
                if (str[left] != str[right]) {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }

        // 字符串中第一个不重复的字符
        public static char? FirstNoneRepeateChar(string str) {
            if (string.IsNullOrEmpty(str)) {
                return null;
            }
            var dic = new Dictionary<char, int>();
            foreach (var c in str) {
                if (dic.ContainsKey(c)) {
                    dic[c]++;
                }else {
                    dic[c] = 0;
                }
            }
            foreach (var d in dic) {
                if (d.Value == 0) {
                    return d.Key;
                }
            }

            return null;
        }
    }


}
