using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class GetType : ObjectFunctionNode<ExecutionContext, Type>
    {
        public ObjectArgument<object> Object;

        protected override Type Compute(ExecutionContext context) => Object.ReadObject(context)?.GetType();
    }
}
