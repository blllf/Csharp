using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Base.Generic {
    public class User : ICreationObject<Operator> {

        public Operator Creator { get; private set;}

        public DateTime CreateOn { get; private set;}
    }
}
