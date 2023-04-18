using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class ExecutionListOperationWrapper<C>
        where C : ExecutionContext
    {
        public int Index { get; private set; }
        public ExecutionListOperationHandler<C> Handler { get; private set; }

        public ExecutionListOperationWrapper(ExecutionListOperationHandler<C> handler, int index)
        {
            this.Handler = handler;
            this.Index = index;
        }

        public IOperation Execute(C context) => Handler(context, Index);
    }
}
