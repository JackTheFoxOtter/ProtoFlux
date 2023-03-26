using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class ImpulseDemultiplexer : VoidNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public readonly SyncOperationList Operations;
        public Continuation OnTriggered;
        public readonly ValueOutput<int> Index;

        public IOperation DoOperations(ExecutionContext context, int index)
        {
            Index.Write(index, context);
            return OnTriggered.Target;
        }
    }
}
