using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class AsyncExecutionListOperationWrapper<C>
        where C : ExecutionContext
    {
        public int Index { get; private set; }
        public AsyncExecutionListOperationHandler<C> Handler { get; private set; }

        public AsyncExecutionListOperationWrapper(AsyncExecutionListOperationHandler<C> handler, int index)
        {
            this.Handler = handler;
            this.Index = index;
        }

        public Task<IOperation> ExecuteAsync(C context) => Handler(context, Index);
    }
}
