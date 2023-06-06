using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeName("Get Type")]
    public class GetType : ObjectFunctionNode<ExecutionContext, Type>
    {
        public ObjectArgument<object> Object;

        protected override Type Compute(ExecutionContext context) => Object.ReadObject(context)?.GetType();
    }
}
