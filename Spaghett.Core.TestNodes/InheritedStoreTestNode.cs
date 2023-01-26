using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public abstract class StoreBase<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        ValueLocal<T> local;

        public void SetLocal(T value, ExecutionContext context)
        {
            local.Write(value, context);
        }

        protected override T Compute(ExecutionContext context) => local.Read(context);
    }

    public class TestDerivedStore : StoreBase<float>
    {
        
    }
}
