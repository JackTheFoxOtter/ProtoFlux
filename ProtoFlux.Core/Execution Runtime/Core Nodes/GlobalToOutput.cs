using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeName("Global To Output")]
    [NodeOverload("Core.GlobalToOutput")]
    public class GlobalToValueOutput<T> : ValueFunctionNode<ExecutionContext, T>, IVariable<ExecutionContext, T>
        where T : unmanaged
    {
        public readonly GlobalRef<T> Global;

        public T Read(ExecutionContext context) => Global.Read(context);
        public bool Write(T value, ExecutionContext context) => Global.Write(value, context);

        protected override T Compute(ExecutionContext context) => Global.Read(context);

        void OnGlobalChanged(T value, ExecutionContext context)
        {

        }
    }

    [NodeCategory("Core")]
    [NodeName("Global To Output")]
    [NodeOverload("Core.GlobalToOutput")]
    public class GlobalToObjectOutput<T> : ObjectFunctionNode<ExecutionContext, T>, IVariable<ExecutionContext, T>
    {
        public readonly GlobalRef<T> Global;

        public T Read(ExecutionContext context) => Global.Read(context);
        public bool Write(T value, ExecutionContext context) => Global.Write(value, context);

        protected override T Compute(ExecutionContext context) => Global.Read(context);

        void OnGlobalChanged(T value, ExecutionContext context)
        {

        }
    }
}
