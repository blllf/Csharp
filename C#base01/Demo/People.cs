using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Demo {
    public class People {
        public Enum01 Enum01 { get; set;}

        public string Name { get; set; }


        public void Update(string name) {
            Name = name;
        }

        public People(Enum01 enum01, string name) {
            this.Enum01 = enum01;
            this.Name = name;
        }
    }
}
