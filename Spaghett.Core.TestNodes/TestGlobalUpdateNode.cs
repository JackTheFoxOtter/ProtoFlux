using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestGlobalUpdateNode<T> : VoidNode<ExecutionContext>
    {
        public ExecutionGlobalRefHandler<ExecutionContext, T> OnChanged;

        public readonly GlobalRef<T> Global;

        void OnGlobalChanged(T newValue, ExecutionContext context)
        {
            OnChanged?.Invoke(newValue, context);
        }
    }
}
