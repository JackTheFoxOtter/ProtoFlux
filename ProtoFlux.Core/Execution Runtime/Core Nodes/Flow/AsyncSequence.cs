using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow/Async")]
    [NodeName("Async Sequence")]
    public class AsyncSequence : AsyncActionNode<ExecutionContext>
    {
        public readonly AsyncCallList Calls;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            if (Calls.Count == 0)
                return null;

            for (int i = 0; i < Calls.Count - 1; i++)
                await Calls.GetImpulse(i).ExecuteAsync(context);

            return Calls.GetImpulseTarget(Calls.Count - 1);
        }
    }
}
