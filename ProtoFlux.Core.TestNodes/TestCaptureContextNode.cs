using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestCaptureContextNode : ActionFlowNode<ExecutionContext>
    {
        public ExecutionContext TargetContext;

        protected override void Do(ExecutionContext context)
        {
            TargetContext?.CaptureContextFrom(context);
        }
    }
}
