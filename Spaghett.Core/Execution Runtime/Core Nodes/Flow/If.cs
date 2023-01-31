using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class If : ActionNode<ExecutionContext>
    {
        public Continuation OnTrue;
        public Continuation OnFalse;
        public ValueInput<bool> Condition;

        public override void Run(ExecutionContext context)
        {
            if (Condition.Evaluate(context))
                context.ContinueWith(OnTrue);
            else
                context.ContinueWith(OnFalse);
        }
    }
}
