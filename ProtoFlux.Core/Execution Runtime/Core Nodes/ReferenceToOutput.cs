using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeName("Ref To Output")]
    [NodeOverload("Core.RefToOutput")]
    public class ReferenceToOutput<T> : ObjectFunctionNode<ExecutionContext, T>
        where T : INode
    {
        public Reference<T> Reference;

        protected override T Compute(ExecutionContext context) => Reference.Target;
    }
}
