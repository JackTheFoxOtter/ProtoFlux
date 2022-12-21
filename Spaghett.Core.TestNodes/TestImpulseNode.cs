using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestImpulseNode : ActionFlowNode<ExecutionContext>
    {
        public System.Action OnTriggered;

        public override void Run(ExecutionContext context)
        {
            OnTriggered?.Invoke();
        }
    }
}
