using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("Sequence")]
    public class Sequence : ActionNode<ExecutionContext>
    {
        public readonly CallList Calls;

        protected override IOperation Run(ExecutionContext context)
        {
            if (Calls.Count == 0)
                return null;

            for (int i = 0; i < Calls.Count - 1; i++)
                Calls.GetImpulse(i).Execute(context);

            return Calls.GetImpulseTarget(Calls.Count - 1);
        }
    }
}
