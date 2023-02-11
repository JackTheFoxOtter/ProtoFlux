using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestGlobalListUpdateNode : VoidNode<ExecutionContext>
    {
        public ExecutionGlobalRefListHandler<ExecutionContext, object> OnChanged;

        public readonly GlobalRefList Globals;

        void OnGlobalsChanged<T>(int index, T oldValue, T newValue, ExecutionContext context)
        {
            OnChanged?.Invoke(index, oldValue, newValue, context);
        }
    }
}
