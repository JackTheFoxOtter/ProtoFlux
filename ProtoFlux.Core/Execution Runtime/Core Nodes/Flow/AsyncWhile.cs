using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("Async While")]
    public class AsyncWhile : AsyncActionNode<ExecutionContext>
    {
        public ValueInput<bool> Condition;

        public AsyncCall LoopStart;
        public AsyncCall LoopIteration;
        public Continuation LoopEnd;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            await LoopStart.ExecuteAsync(context);

            while (Condition.Evaluate(context))
            {
                if (context.AbortExecution)
                    throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, true);

                await LoopIteration.ExecuteAsync(context);
            }

            return LoopEnd.Target;
        }
    }
}
