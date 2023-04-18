using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IGlobalRef
    {
        void ClearReference();
        Global UntypedGlobal { get; }
    }

    public interface IGlobalRef<T> : IGlobalRef
    {
        Global<T> Global { get; set; }
    }
}
