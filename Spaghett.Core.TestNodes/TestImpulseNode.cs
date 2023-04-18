using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestImpulseNode : ActionBreakableFlowNode<ExecutionContext>
    {
        public System.Action OnTriggered;
        public bool Continue = true;

        protected override bool Do(ExecutionContext context)
        {
            OnTriggered?.Invoke();

            return Continue;
        }
    }
}
