using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestDualActionNode : VoidNode<ExecutionContext>
    {
        public readonly Operation First;
        public readonly Operation Second;

        public event System.Action OnFirst;
        public event System.Action OnSecond;

        public void DoFirst(ExecutionContext context)
        {
            OnFirst?.Invoke();
        }

        public void DoSecond(ExecutionContext context)
        {
            OnSecond?.Invoke();
        }
    }
}
