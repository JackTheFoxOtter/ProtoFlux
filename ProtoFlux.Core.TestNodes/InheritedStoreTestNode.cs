using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public abstract class StoreBase<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        ValueLocal<T> local;

        public ValueArgument<T> Input;

        public void SetLocal(T value, ExecutionContext context)
        {
            local.Write(value, context);
        }

        protected override T Compute(ExecutionContext context) => Combine(local.Read(context), Input.ReadValue(context));

        protected abstract T Combine(T a, T b);
    }

    public class TestDerivedStore : StoreBase<float>
    {
        protected override float Combine(float a, float b) => a + b;
    }
}
