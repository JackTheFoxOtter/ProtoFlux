using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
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
