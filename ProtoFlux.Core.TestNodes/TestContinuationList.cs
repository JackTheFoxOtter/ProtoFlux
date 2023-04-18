using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestContinuationList : ActionNode<ExecutionContext>
    {
        public ValueInput<int> ImpulseIndex;

        public readonly ContinuationList Impulses;

        protected override IOperation Run(ExecutionContext context)
        {
            if (Impulses.Count == 0)
                return null;

            if (Impulses.Count == 1)
                return Impulses.GetImpulseTarget(0);

            return Impulses.GetImpulseTarget(ImpulseIndex.Evaluate(context));
        }
    }
}
