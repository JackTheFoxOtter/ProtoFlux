using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class AsyncWhile : AsyncActionNode<ExecutionContext>
    {
        public ValueInput<bool> Condition;

        public AsyncCall LoopStart;
        public AsyncCall LoopIteration;
        public Continuation LoopEnd;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            await LoopStart.ExecuteAsync(context).ConfigureAwait(false);

            while (Condition.Evaluate(context))
                await LoopIteration.ExecuteAsync(context).ConfigureAwait(false);

            return LoopEnd.Target;
        }
    }
}
