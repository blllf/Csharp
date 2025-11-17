using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.ExtendedMethod {

    /// <summary>
    /// 定义扩展方法
    /// 必须是个静态类
    /// 优先级低于实例方法：如果类型本身有同名方法，会优先调用实例方法。
    /// 不能访问 private 成员：扩展方法只能使用公共 API。
    /// </summary>
    public static class MyExtensions {

        // 扩展方法1：判断字符串是否为 null 或空格
        public static bool MyIsNullOrWhiteSpace(this string str) {
            return string.IsNullOrWhiteSpace(str);
        }

        // 扩展方法2：反转字符串
        public static string MyReverse(this string str) {
            if (string.IsNullOrEmpty(str)) {    
                return str;
            }
            return new string(str.Reverse().ToArray());
        }

    }
}
