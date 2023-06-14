using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    // TODO!!! Eliminate relays in evaluation sequences? Could short-circuit them and effectively treat them
    // as they don't exist. This could give some speedups. Though it must deal with cases where they read a value
    // from locals, which the relay would then push onto the stack

    [NodeCategory("Core")]
    [NodeOverload("Core.Relay")]
    public class ValueRelay<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public override bool IsPassthrough => true;

        public ValueArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadValue(context);
    }

    [NodeCategory("Core")]
    [NodeOverload("Core.Relay")]
    public class ObjectRelay<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public override bool IsPassthrough => true;

        public ObjectArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadObject(context);
    }

    [NodeCategory("Core")]
    [NodeName("Continuation Relay")]
    [NodeOverload("Core.ContinuationRelay")]
    public class ContinuationRelay : ActionFlowNode<ExecutionContext>
    {
        protected override void Do(ExecutionContext context) {  }

        public override ExecutionOperationHandler<T> GetOperationHandler<T>(int index) => null;

        public override bool IsOperationPassthrough(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return true;
        }
    }

    [NodeCategory("Core")]
    [NodeName("Call Relay")]
    [NodeOverload("Core.CallRelay")]
    public class CallRelay : ActionNode<ExecutionContext>
    {
        public Call OnTriggered;

        protected override IOperation Run(ExecutionContext context) => OnTriggered.Target;

        public override ExecutionOperationHandler<T> GetOperationHandler<T>(int index) => null;

        public override bool IsOperationPassthrough(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return true;
        }
    }

    [NodeCategory("Core")]
    [NodeName("Async Relay")]
    [NodeOverload("Core.CallRelay")]
    public class AsyncCallRelay : AsyncActionNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        protected override Task<IOperation> RunAsync(ExecutionContext context) => Task.FromResult(OnTriggered.Target);

        public override AsyncExecutionOperationHandler<T> GetAsyncOperationHandler<T>(int index) => null;

        public override bool IsOperationPassthrough(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return true;
        }
    }
}
