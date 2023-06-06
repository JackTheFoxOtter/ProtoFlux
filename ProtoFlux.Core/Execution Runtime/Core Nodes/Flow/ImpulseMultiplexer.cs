using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("Multiplex")]
    public class ImpulseMultiplexer : ActionNode<ExecutionContext>
    {
        public ValueInput<int> Index;
        public readonly ContinuationList Impulses;

        protected override IOperation Run(ExecutionContext context)
        {
            var _index = Index.Evaluate(context);

            if (_index < 0 || _index >= Impulses.Count)
                return null;

            return Impulses.GetImpulseTarget(_index);
        }
    }
}
