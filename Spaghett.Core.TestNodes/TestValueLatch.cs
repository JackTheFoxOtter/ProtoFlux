using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestValueLatch<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public ValueInput<T> Value;
        public ValueInput<T> Dummy;

        ValueStore<T> _store;

        protected override T Compute(ExecutionContext context) => _store.Read(context);

        public void Store(ExecutionContext context)
        {
            var value = Value.Evaluate(context);
            _store.Write(value, context);
        }
    }
}
