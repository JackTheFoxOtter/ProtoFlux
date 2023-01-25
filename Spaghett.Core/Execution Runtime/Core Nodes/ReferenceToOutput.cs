using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.RefToOutput")]
    public class ReferenceToOutput<T> : ObjectFunctionNode<ExecutionContext, T>
        where T : INode
    {
        public Reference<T> Reference;

        protected override T Compute(ExecutionContext context) => Reference.Target;
    }
}
