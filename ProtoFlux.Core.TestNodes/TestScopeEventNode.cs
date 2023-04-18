using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestScopeEventNode : VoidNode<ExecutionContext>, IScopeEventListener<ExecutionContext>
    {
        public event Action<ExecutionContext> OnAdded;
        public event Action<ExecutionContext> OnRemoved;

        public void AddedToScope(ExecutionContext context)
        {
            OnAdded?.Invoke(context);
        }

        public void RemovedFromScope(ExecutionContext context)
        {
            OnRemoved?.Invoke(context);
        }
    }
}
