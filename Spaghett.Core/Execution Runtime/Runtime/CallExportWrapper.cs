using Spaghett.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public class CallExportWrapper<C> : ImpulseExportWrapper<C>
        where C : ExecutionContext
    {
        public CallExportWrapper(int index) : base(index)
        {

        }

        public IOperation Execute(C context)
        {
            if (ShouldBeContinuation(context))
                context.ImpulseExport = Index;
            else
                context.InvokeImpulseExport(Index);

            // We cannot have any in-context continuations
            return null;
        }
    }
}
