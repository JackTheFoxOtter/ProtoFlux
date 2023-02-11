using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.GlobalToOutput")]
    public class GlobalToValueOutput<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public readonly GlobalRef<T> Global;

        protected override T Compute(ExecutionContext context) => context.CurrentScope.ReadGlobal<T>(Global);

        void OnGlobalChanged(T oldValue, T newValue, ExecutionContext context)
        {

        }
    }

    [NodeOverload("Core.GlobalToOutput")]
    public class GlobalToObjectOutput<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public readonly GlobalRef<T> Global;

        protected override T Compute(ExecutionContext context) => context.CurrentScope.ReadGlobal<T>(Global);

        void OnGlobalChanged(T oldValue, T newValue, ExecutionContext context)
        {

        }
    }
}
