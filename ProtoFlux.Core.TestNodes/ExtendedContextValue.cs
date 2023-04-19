using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class ExtendedContextLocalValue<T> : ValueFunctionNode<ExtendedExecutionContext, T>, IVariable<ExtendedExecutionContext, T>
        where T : unmanaged
    {
        ValueLocal<T> _data;

        protected override T Compute(ExtendedExecutionContext context) => _data.Read(context);

        public T Read(ExtendedExecutionContext context) => _data.Read(context);
        public bool Write(T value, ExtendedExecutionContext context)
        {
            _data.Write(value, context);
            return true;
        }
    }
}
