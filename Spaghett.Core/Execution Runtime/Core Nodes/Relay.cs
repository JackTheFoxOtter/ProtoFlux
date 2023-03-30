using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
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

        public ValueArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadValue(context);
    }

    [NodeOverload("Core.Relay")]
    public class ObjectRelay<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public override bool IsPassthrough => true;

        public ObjectArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadObject(context);
    }

    [NodeOverload("Core.ContinuationRelay")]
    public class ContinuationRelay : ActionFlowNode<ExecutionContext>
    {
        protected override void Do(ExecutionContext context) {  }
    }

    [NodeOverload("Core.CallRelay")]
    public class CallRelay : VoidNode<ExecutionContext>
    {
        public readonly Operation Trigger;
        public Call OnTriggered;

        void DoTrigger(ExecutionContext context)
        {
            OnTriggered.Execute(context);
        }
    }

    [NodeOverload("Core.CallRelay")]
    public class AsyncCallRelay : VoidNode<ExecutionContext>
    {
        public readonly AsyncOperation Trigger;
        public AsyncCall OnTriggered;

        async Task DoTrigger(ExecutionContext context)
        {
            await OnTriggered.ExecuteAsync(context);
        }
    }
}
