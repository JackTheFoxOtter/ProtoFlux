using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public delegate void ExecutionNodeOperation<T, C>(T node, C context)
        where T : INode
        where C : ExecutionContext;
}
