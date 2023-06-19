using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeName("Link")]
    public class Link : VoidNode<ExecutionContext>
    {
        public readonly Reference<INode> A;
        public readonly Reference<INode> B;
    }
}
