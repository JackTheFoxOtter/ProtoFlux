using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    // TODO!!! Eliminate relays in evaluation sequences? Could short-circuit them and effectively treat them
    // as they don't exist. This could give some speedups. Though it must deal with cases where they read a value
    // from locals, which the relay would then push onto the stack

    [NodeOverload("Core.Relay")]
    public class ValueRelay<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public override bool IsPassthrough => true;

        public ValueInput<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadValue(context);
    }

    [NodeOverload("Core.Relay")]
    public class ObjectRelay<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public override bool IsPassthrough => true;

        public ObjectInput<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadObject(context);
    }

    [NodeOverload("Core.ImpulseRelay")]
    public class ImpulseRelay : ActionFlowNode<ExecutionContext>
    {
        public override void Run(ExecutionContext context)
        {
            // Nothing to do, it just relays the flow
        }
    }
}
