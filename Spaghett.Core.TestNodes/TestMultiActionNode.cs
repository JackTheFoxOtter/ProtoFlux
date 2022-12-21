using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestMultiActionNode : VoidNode<ExecutionContext>
    {
        public readonly ActionList Multi;

        public event System.Action<int> OnTriggered;

        public void DoMulti(ExecutionContext context, int index)
        {
            OnTriggered?.Invoke(index);
        }
    }
}
