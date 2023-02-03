using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal class AsyncOperationSequence<C> : OperationSequence<C, IAsyncOperation, AsyncExecutionOperationHandler<C>>
        where C : ExecutionContext
    {
        public AsyncOperationSequence(ExecutionRuntime<C> runtime, IAsyncOperation origin) : base(runtime, origin)
        {
        }

        protected override AsyncExecutionOperationHandler<C> GetHandler(IAsyncOperation operation)
        {
            switch (operation)
            {
                case Spaghett.Core.AsyncOperation nodeOperation:
                    return ((IExecutionNode)nodeOperation.OwnerNode).GetAsyncOperationHandler<C>(nodeOperation.Index);

                case AsyncOperationList.Operation listOperation:
                    return ((IExecutionNode)listOperation.OwnerNode).GetDynamicAsyncOperationHandler<C>(listOperation.List.Index, listOperation.Index);

                case MixedOperationList.Operation mixedListOperation:
                    if (!mixedListOperation.IsAsync)
                        throw new InvalidOperationException("Target list operation is sync, cannot get handler for AsyncOperationSequence");

                    return ((IExecutionNode)mixedListOperation.OwnerNode).GetDynamicAsyncOperationHandler<C>(mixedListOperation.List.Index, mixedListOperation.Index);

                case IExecutionAsyncOperationNode selfOperationNode:
                    return selfOperationNode.GetAsyncHandler<C>();

                case AsyncCallExport asyncExport:
                    var asyncWrapper = new AsyncCallExportWrapper<C>(asyncExport.Index);
                    return asyncWrapper.ExecuteAsync;

                case ContinuationExport continuation:
                    var continuationWrapper = new ContinuationExportWrapper<C>(continuation.Index);
                    return continuationWrapper.ExecuteAsync;

                default:
                    throw new ArgumentException("Could not extract handler from: " + operation);
            }
        }

        internal async Task<IOperation> ExecuteAsync(C context)
        {
            IOperation next = null;

            foreach (var operation in operationSequence)
            {
                if (Runtime.IsEvaluationDirty(context))
                    Runtime.ClearEvaluatedFlags(context);

                next = await operation(context).ConfigureAwait(false);

                if (next == null)
                    return null;
            }

            return next;
        }
    }
}
