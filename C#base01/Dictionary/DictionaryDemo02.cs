using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Dictionary {
    public class DictionaryDemo02 {
        static void Main(string[] args) {
            var bookList = new List<Book>();
            bookList.AddRange(new Book[] {
                new Book() { Id = 1, Price = 10 },
                new Book() { Id = 2, Price = 20 },
                new Book() { Id = 3, Price = 30 },
                new Book() { Id = 4, Price = 40 },
            });

            // 最终生成一个以书籍ID为键、价格为值的字典对象bookDic
            //var bookDic = bookList.ToDictionary(x => x.id, x => x.Price);
            // 转换后的bookDic是一个以书籍id为键、书籍对象为值的字典集合
            var bookDic = bookList.ToDictionary(x => x.Id);

            bookDic.ToList().ForEach(x => Console.WriteLine(x));
            Console.WriteLine("book_1 : {0}, {1}" , bookDic[1].Id, bookDic[1].Price);

        }
        public class Book {
            public int Id { get; set;}
            public int Price { get; set;}
        }


    }
}
