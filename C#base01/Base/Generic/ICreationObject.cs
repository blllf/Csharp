using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Base.Generic {
    public interface ICreationObject<TUser> {
        TUser Creator { get;}

        DateTime CreateOn { get;}

    }
}
