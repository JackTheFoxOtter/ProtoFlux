using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestEvaluateValueOnImpulseNode<T> : ActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Value;

        public event Action<T> OnTriggered;

        protected override void Do(ExecutionContext context)
        {
            var v = Value.Evaluate(context);

            OnTriggered?.Invoke(v);
        }
    }

    public class TestEvaluateObjectOnImpulseNode<T> : ActionFlowNode<ExecutionContext>
    {
        public ObjectInput<T> Value;

        public event Action<T> OnTriggered;

        protected override void Do(ExecutionContext context)
        {
            var v = Value.Evaluate(context);

            OnTriggered?.Invoke(v);
        }
    }
}
