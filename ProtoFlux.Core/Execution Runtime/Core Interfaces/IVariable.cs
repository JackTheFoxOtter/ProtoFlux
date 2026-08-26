using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    [PreserveInterfaceOnOverload]
    public interface IVariable<C,T> : INode
        where C : ExecutionContext
    {
        T Read(C context);
        bool Write(T value, C context);
    }
}
