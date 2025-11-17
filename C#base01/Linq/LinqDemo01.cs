using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Linq {
    public class LinqDemo01 {
        static void Main(string[] args) {
            List<Person> list = new List<Person>() {
                new Person() { Id = 1, Name = "张三", Age = 18 , Salary = 1200 },
                new Person() { Id = 2, Name = "李四", Age = 19 , Salary = 2000},
                new Person() { Id = 3, Name = "王五", Age = 19 , Salary = 2500},
                new Person() { Id = 4, Name = "赵六", Age = 21 , Salary = 1200},
            };

            // count 获取数据条数
            //int count = list.Count();
            //int count = list.Where(p => p.Age > 18).Count();
            //Console.WriteLine(count);


            // 获取一条数据
            //Single: 如果确认有且只有一条满足要求的数据那么就用Single方法。如果没有满足条件的数据或者满足条件的数据多于一条Single方法就会抛出异常
            //Person person = list[0];
            Person person = list.Single(p => p.Id == 1);
            //Console.WriteLine(person);
            //SingleOrDefault:如果确认最多只有一条满足要求的数据那么就用SingleOrDefaut方法。
            //如果没有满足条件的数据，SingleOrDefault方法就会返回类型的默认值。如果满足条件的数据多于一条SingleOrDefault方法就会抛出异需
            Person person1 = list.SingleOrDefault (x => x.Name == "123");
            //Console.WriteLine(person1);
            //First; 如果满足条件的数据有一条或者多条。First方法就会返回第一条数据; 如果没有满足条件的数据，First方法就会抛出异常
            //FirstOrDefaut:如果满足条件的数据有一条或者多条，FirstOrDefautt方法就会返回第一条数据; 如果没有满足条件的数据,FirstOrDefauit方法就会返回类型的认值。



            // 排序
            // 升序
            //IOrderedEnumerable<Person> people = list.OrderBy(a => a.Age);
            // 降序
            //IOrderedEnumerable<Person> people = list.OrderByDescending(a => a.Age);
            // 先按照年龄升序排序如果年龄相同，再按照工资降序排序
            /*IOrderedEnumerable<Person> people = list.OrderBy(a => a.Age).ThenByDescending(a => a.Salary);
            foreach (var item in people) {
                Console.WriteLine(item);
            }*/
            /*int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            IOrderedEnumerable<int> newNums = nums.OrderByDescending(a => a);
            foreach (var item in newNums) {
                Console.WriteLine(item);
            }*/
            /*IOrderedEnumerable<Person> people = list.OrderByDescending(a => a.Name[a.Name.Length - 1]);
            foreach (var item in people) {
                Console.WriteLine(item);
            }*/



            //限制结果集 取部分数据 应用场景分页查询
            //IEnumerable<Person> people = list.Skip(1);
            //IEnumerable<Person> people = list.Take(2);
            //IEnumerable<Person> people = list.Skip(2).Take(2);
            //先过滤出年龄大于等于18的用户，然后在按照年龄进行升序排序，排序完成后，跳过第1条，取2条记录
            /*var people = list.Where(a => a.Age >= 18).OrderBy(a => a.Age).Skip(1).Take(2);
            foreach (var item in people) {
                Console.WriteLine(item);
            }*/



            //聚合函数
            /*int maxSalary = list.Max(a => a.Salary);
            Console.WriteLine("最大工资 " + maxSalary);
            int minSalary = list.Min(a => a.Salary);
            Console.WriteLine("最小工资 " + minSalary);
            int sumSalary = list.Sum(a => a.Salary);
            Console.WriteLine("总工资 " + sumSalary);
            double avgSalary = list.Average(a => a.Salary);
            Console.WriteLine("平均工资是 " + avgSalary);*/


            //分组
            //问题:根据年龄进行分组，然后计算组内的人数，平均工资等
            /*IEnumerable<IGrouping<int, Person>> hm = list.GroupBy(a => a.Age);
            foreach (var groupItem in hm) {
                Console.WriteLine(groupItem.Key);
                var count = groupItem.Count();
                Console.WriteLine("组内人数 " + count);
                Console.WriteLine("组内平均工资 " + groupItem.Average(a => a.Salary));
                foreach (var item in groupItem) {
                    Console.WriteLine("最内成员 " + item);
                }
            }*/

            //投影
            //var enumerable = list.Select(a => new { a.Name, a.Age, a.Salary });    
            /*IEnumerable<string> enumerable = list.Select(a => a.Name);
            foreach (var item in enumerable) {
                Console.WriteLine(item);
            }*/

            //var result = list.GroupBy(a => a.Age).Select(a => a.Key);
            /*var result = list.GroupBy(a => a.Age).Select(g => new {
                Age = g.Key,
                Ids = g.Select(a => a.Id)
            });
            foreach (var item in result)
            {
                Console.WriteLine("Age: " + item.Age);
                foreach (var item1 in item.Ids) {
                    Console.WriteLine("Ids: " + item1);
                } 
            }*/
            //•	ToList() 将 IEnumerable<int> 转换为 List<int>，这样你就可以使用 List<T> 特有的方法，如 ForEach、Add、Remove 等。
            var peo = list.Select(a => a.Id).ToList();
            peo.ForEach(a => Console.WriteLine(a));


        }

        class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public int Salary { get; set; }

            override public string ToString()
            {
                return $"Id:{Id},Name:{Name},Age:{Age},Salary:{Salary}";
            }
        
        }
    }
}
