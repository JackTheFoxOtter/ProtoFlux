using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("Async For")]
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

            await LoopStart.ExecuteAsync(context);

            if (_count > 0)
            {
                if (_reverse)
                {
                    for (int i = _count - 1; i >= 0; i--)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, true);

                        Iteration.Write(i, context);
                        await LoopIteration.ExecuteAsync(context);
                    }
                }
                else
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, true);

                        Iteration.Write(i, context);
                        await LoopIteration.ExecuteAsync(context);
                    }

                    Iteration.Write(0, context);
                }
            }

            return LoopEnd.Target;
        }
    }
}
