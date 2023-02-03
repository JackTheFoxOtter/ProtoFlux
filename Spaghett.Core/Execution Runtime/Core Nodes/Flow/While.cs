using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class While : ActionNode<ExecutionContext>
    {
        public ValueInput<bool> Condition;

        public Continuation LoopStart;
        public Continuation LoopIteration;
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
