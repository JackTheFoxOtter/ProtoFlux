using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public class ContinuationExportWrapper<C> : ImpulseExportWrapper<C>
        where C : ExecutionContext
    {
        public ContinuationExportWrapper(int index) : base(index)
        {

        }

        public IOperation Execute(C context)
        {
            if (ShouldBeContinuation(context))
                context.ImpulseExport = Index;
            else
                throw new InvalidOperationException("Continuation export must be a continuation!");

            // We cannot have any in-context continuations
            return null;
        }

        public async Task<IOperation> ExecuteAsync(C context) => Execute(context);
    }
}
