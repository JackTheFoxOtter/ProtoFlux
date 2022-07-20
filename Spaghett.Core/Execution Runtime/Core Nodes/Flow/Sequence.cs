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
        [ImplicitImpulse]
        public readonly ImpulseList Impulses;

        public override void Run(ExecutionContext context)
        {
            
        }
    }
}
