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

    public delegate Task<IOperation> AsyncExecutionOperationHandler<in C>(C context) where C : ExecutionContext;
    public delegate Task<IOperation> AsyncExecutionListOperationHandler<in C>(C context, int index) where C : ExecutionContext;

    public delegate void ExecutionImpulseExportHandler(ExecutionContext context, int index);
    public delegate Task ExecutionAsyncImpulseExportHandler(ExecutionContext context, int index);

    public delegate void VoidExecutionOperationHandler<in C>(C context) where C : ExecutionContext;
    public delegate Task AsyncVoidExecutionOperationHandler<in C>(C context) where C : ExecutionContext;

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

    public class AsyncVoidExecutionOperationWrapper<C>
        where C : ExecutionContext
    {
        public readonly AsyncVoidExecutionOperationHandler<C> handler;

        public AsyncVoidExecutionOperationWrapper(AsyncVoidExecutionOperationHandler<C> handler)
        {
            this.handler = handler;
        }

        public async Task<IOperation> RunAsync(C context)
        {
            await handler(context).ConfigureAwait(false);
            return null;
        }
    }
}
