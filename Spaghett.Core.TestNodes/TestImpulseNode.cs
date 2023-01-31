using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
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
