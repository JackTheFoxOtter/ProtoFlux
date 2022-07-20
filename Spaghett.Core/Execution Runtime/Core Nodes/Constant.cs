using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Constant")]
    public class ValueConstant<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public T Value;

        protected override T Compute(ExecutionContext context)
        {
            Console.WriteLine("Evaluating ValueConstant: " + Value);
            return Value;
        }
    }

    [NodeOverload("Core.Constant")]
    public class ObjectConstant<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public T Value;

        protected override T Compute(ExecutionContext context) => Value;
    }
}
