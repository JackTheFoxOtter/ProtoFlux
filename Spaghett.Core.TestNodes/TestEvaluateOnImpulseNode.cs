using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestEvaluateOnImpulseNode<T> : ActionNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Value;

        public event Action<T> OnTriggered;

        public override void Run(ExecutionContext context)
        {
            var v = Value.Evaluate(context);

            OnTriggered?.Invoke(v);
        }
    }
}
