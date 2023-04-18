using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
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
                LoopIteration.Execute(context);

            return LoopEnd.Target;
        }
    }
}
