using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class Unbox<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public ObjectArgument<object> Input;

        protected override T Compute(ExecutionContext context)
        {
            if (Input.ReadObject(context) is T value)
                return value;

            return default;
        }
    }
}
