using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class ImpulseMultiplexer : ActionNode<ExecutionContext>
    {
        public ValueInput<int> Index;
        public readonly ContinuationList Impulses;

        public override void Run(ExecutionContext context)
        {
            var _index = Index.Evaluate(context);

            if (_index < 0 || _index >= Impulses.Count)
                return;

            context.ContinueWith(Impulses.GetImpulseTarget(_index));
        }
    }
}
