using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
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
