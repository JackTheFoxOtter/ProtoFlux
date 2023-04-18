using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestEvaluateOnAsyncImpulseNode<T> : AsyncActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Value;

        public event Func<T, Task> OnTriggered;

        protected override async Task Do(ExecutionContext context)
        {
            var v = Value.Evaluate(context);

            await OnTriggered(v);
        }
    }
}
