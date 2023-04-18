using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestGlobalListUpdateNode : VoidNode<ExecutionContext>
    {
        public ExecutionGlobalRefListHandler<ExecutionContext, object> OnChanged;

        public readonly GlobalRefList Globals;

        void OnGlobalsChanged<T>(int index, T value, ExecutionContext context)
        {
            OnChanged?.Invoke(index, value, context);
        }
    }
}
