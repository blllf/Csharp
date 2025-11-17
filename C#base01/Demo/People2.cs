using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Demo {
    public class People2 {

        public string Name { get; set; }

        public People2(string name) {
            Name = name;
        }

        public void Update(string name) {
            Name = name;
        }
    }
}
