using Spaghett.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public delegate IOperation ExecutionOperationHandler<in C>(C context) where C : ExecutionContext;
    public delegate IOperation ExecutionListOperationHandler<in C>(C context, int index) where C : ExecutionContext;

    public delegate void ExecutionImpulseExportHandler(ExecutionContext context, int index);

    public delegate void VoidExecutionOperationHandler<in C>(C context) where C : ExecutionContext;

    public class VoidExecutionOperationWrapper<C>
        where C : ExecutionContext
    {
        public readonly VoidExecutionOperationHandler<C> handler;

        public VoidExecutionOperationWrapper(VoidExecutionOperationHandler<C> handler)
        {
            this.handler = handler;
        }

        public IOperation Run(C context)
        {
            handler(context);
            return null;
        }
    }
}
