using C_base01.Demo2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Demo {
    public class TestEnum {
        // 验证引用与值对象的区别
        static void Main(string[] args) {

            var people1 = new People(Enum01.apple, "bailongfei1");
            //var people2 = new People2("bailongfei2");
            var people3 = new People3("bailongfei3");

            Console.WriteLine("people1 初始值：{0}, people3 初始值：{1}", people1.Name, people3.Name);

            var people11 = people1;

            var people33 = people3;

            people11.Name = "new-bailongfei1";
            people33.Name = "new-bailongfei3";

            Console.WriteLine("people1 当前值：{0}, people3 当前值：{1}", people1.Name, people3.Name); //输出： new-bailongfei1, bailongfei3
            //Console.WriteLine("people33 当前值：{0}, people3 当前值：{1}", people33.Name, people3.Name); //输出：new-bailongfei3, struct_baiongfei


            //var person = new Person {
            //    Enum02 = Enum02.apple,
            //};
            //var people = new People {
            //    Enum01 = (Enum01)person.Enum02,
            //};

            //Console.WriteLine("people " + people.Enum01);

        }
    }
}
