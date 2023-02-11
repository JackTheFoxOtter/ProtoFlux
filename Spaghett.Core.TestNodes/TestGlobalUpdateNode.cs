using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestGlobalUpdateNode<T> : VoidNode<ExecutionContext>
    {
        public ExecutionGlobalRefHandler<ExecutionContext, T> OnChanged;

        public readonly GlobalRef<T> Global;

        void OnGlobalChanged(T oldValue, T newValue, ExecutionContext context)
        {
            OnChanged?.Invoke(oldValue, newValue, context);
        }
    }
}
