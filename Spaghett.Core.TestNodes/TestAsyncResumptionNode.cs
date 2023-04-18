using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestAsyncResumptionNode : ActionNode<ExecutionContext>
    {
        public ExecutionContext TargetContext;

        public AsyncResumption Next;

        protected override IOperation Run(ExecutionContext context)
        {
            TargetContext?.CaptureContextFrom(context);

            return null;
        }
    }
}
