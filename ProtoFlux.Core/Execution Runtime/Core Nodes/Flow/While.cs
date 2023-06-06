using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using static System.Net.Mime.MediaTypeNames;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("While")]
    public class While : ActionNode<ExecutionContext>
    {
        public ValueInput<bool> Condition;

        public Call LoopStart;
        public Call LoopIteration;
        public Continuation LoopEnd;

        protected override IOperation Run(ExecutionContext context)
        {
            LoopStart.Execute(context);

            while (Condition.Evaluate(context))
            {
                if (context.AbortExecution)
                    throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, false);

                LoopIteration.Execute(context);
            }

            return LoopEnd.Target;
        }
    }
}
