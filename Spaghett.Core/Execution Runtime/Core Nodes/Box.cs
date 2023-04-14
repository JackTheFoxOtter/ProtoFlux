using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Box")]
    public class Box<T> : ObjectFunctionNode<ExecutionContext, object>
        where T : unmanaged
    {
        public ValueArgument<T> Input;

        protected override object Compute(ExecutionContext context) => Input.ReadValue(context);
    }
}
