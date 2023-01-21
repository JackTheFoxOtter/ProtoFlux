using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Store")]
    public class StoredValue<T> : ValueFunctionNode<ExecutionContext, T>, IVariable<ExecutionContext, T>
        where T : unmanaged
    {
        ValueStore<T> _data;

        protected override T Compute(ExecutionContext context) => _data.Read(context);

        public T Read(ExecutionContext context) => _data.Read(context);
        public void Write(T value, ExecutionContext context) => _data.Write(value, context);
    }

    [NodeOverload("Core.Store")]
    public class StoredObject<T> : ObjectFunctionNode<ExecutionContext, T>, IVariable<ExecutionContext, T>
    {
        StoredObject<T> _data;

        protected override T Compute(ExecutionContext context) => _data.Read(context);

        public T Read(ExecutionContext context) => _data.Read(context);
        public void Write(T value, ExecutionContext context) => _data.Write(value, context);
    }
}
