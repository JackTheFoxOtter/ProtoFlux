using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("For")]
    public class For : ActionNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public ValueInput<int> Count;
        public ValueInput<bool> Reverse;

        public Call LoopStart;
        public Call LoopIteration;
        public Continuation LoopEnd;

        public readonly ValueOutput<int> Iteration;

        protected override IOperation Run(ExecutionContext context)
        {
            var _count = Count.Evaluate(context);
            var _reverse = Reverse.Evaluate(context);

            LoopStart.Execute(context);

            if (_count > 0)
            {
                if (_reverse)
                {
                    for (int i = _count - 1; i >= 0; i--)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, false, 
                                $"For Count: {_count}, Reverse: {_reverse}, Index: {i}");

                        Iteration.Write(i, context);
                        LoopIteration.Execute(context);
                    }
                }
                else
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, false,
                                $"For Count: {_count}, Reverse: {_reverse}, Index: {i}");

                        Iteration.Write(i, context);
                        LoopIteration.Execute(context);
                    }

                    Iteration.Write(0, context);
                }
            }

            return LoopEnd.Target;
        }
    }
}
