using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestGlobalBase<T> : VoidNode<ExecutionContext>
    {
        public readonly GlobalRef<T> Data;

        void OnDataChanged(T data, ExecutionContext context)
        {

        }
    }

    public class TestGlobalDerived<T> : TestGlobalBase<List<T>>
    {
    }
}
