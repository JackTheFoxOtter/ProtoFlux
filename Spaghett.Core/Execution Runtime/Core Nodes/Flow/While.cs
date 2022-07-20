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

        public Impulse LoopStart;
        public Impulse LoopIteration;
        public Impulse LoopEnd;

        public override void Run(ExecutionContext context)
        {
            LoopStart.Execute(context);

            while (Condition.Evaluate(context))
                LoopIteration.Execute(context);

            context.ContinueWith(LoopEnd);
        }
    }
}
