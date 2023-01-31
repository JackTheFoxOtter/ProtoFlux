using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class Sequence : ActionNode<ExecutionContext>
    {
        public readonly CallList Impulses;

        public override void Run(ExecutionContext context)
        {
            if (Impulses.Count == 0)
                return;

            for (int i = 0; i < Impulses.Count - 1; i++)
                Impulses.GetImpulse(i).Execute(context);

            context.ContinueWith(Impulses.GetImpulseTarget(Impulses.Count - 1));
        }
    }
}
