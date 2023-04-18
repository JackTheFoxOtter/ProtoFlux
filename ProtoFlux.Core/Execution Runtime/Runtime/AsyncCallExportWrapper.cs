using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public class AsyncCallExportWrapper<C> : ImpulseExportWrapper<C>
        where C : ExecutionContext
    {
        public AsyncCallExportWrapper(int index) : base(index)
        {

        }

        public async Task<IOperation> ExecuteAsync(C context)
        {
            if (ShouldBeContinuation(context))
                context.ImpulseExport = Index;
            else
                await context.InvokeAsyncImpulseExport(Index);

            // We cannot have any in-context continuations
            return null;
        }
    }
}
