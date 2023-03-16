using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestContinuationList : ActionNode<ExecutionContext>
    {
        [ConditionalInput]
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
