using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class AsyncFor : AsyncActionNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public ValueInput<int> Count;
        public ValueInput<bool> Reverse;

        public AsyncCall LoopStart;
        public AsyncCall LoopIteration;
        public Continuation LoopEnd;

        public readonly ValueOutput<int> Iteration;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            var _count = Count.Evaluate(context);
            var _reverse = Reverse.Evaluate(context);

            await LoopStart.ExecuteAsync(context).ConfigureAwait(false);

            if (_reverse)
            {
                for (int i = _count - 1; i >= 0; i--)
                {
                    Iteration.Write(i, context);
                    await LoopIteration.ExecuteAsync(context).ConfigureAwait(false);
                }
            }
            else
            {
                for (int i = 0; i < _count; i++)
                {
                    Iteration.Write(i, context);
                    await LoopIteration.ExecuteAsync(context).ConfigureAwait(false);
                }
            }

            return LoopEnd.Target;
        }
    }
}
