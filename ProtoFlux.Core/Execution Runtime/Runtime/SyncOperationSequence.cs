using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    internal class SyncOperationSequence<C> : OperationSequence<C, ISyncOperation, ExecutionOperationHandler<C>>
        where C : ExecutionContext
    {
        public SyncOperationSequence(ExecutionRuntime<C> runtime, ISyncOperation origin) : base(runtime, origin)
        {
        }

        public override bool IsAsync => false;

        protected override ExecutionOperationHandler<C> GetHandler(IOperation operation)
        {
            IExecutionNode node;

            switch(operation)
            {
                case ProtoFlux.Core.Operation nodeOperation:
                    node = (IExecutionNode)nodeOperation.OwnerNode;

                    if (node.IsOperationPassthrough(nodeOperation.Index))
                        return null;

                    return node.GetOperationHandler<C>(nodeOperation.Index);

                case SyncOperationList.Operation listOperation:
                    return ((IExecutionNode)listOperation.OwnerNode).GetDynamicOperationHandler<C>(listOperation.List.Index, listOperation.Index);

                case MixedOperationList.Operation mixedListOperation:
                    if (mixedListOperation.IsAsync)
                        throw new InvalidOperationException("Target list operation is async, cannot get handler for SyncOperationSequence");

                    return ((IExecutionNode)mixedListOperation.OwnerNode).GetDynamicOperationHandler<C>(mixedListOperation.List.Index, mixedListOperation.Index);

                case IExecutionOperationNode selfOperationNode:
                    return selfOperationNode.GetHandler<C>();

                case CallExport callExport:
                    var callWrapper = new CallExportWrapper<C>(callExport.Index);
                    return callWrapper.Execute;

                case ContinuationExport continuationExport:
                    var continationWrapper = new ContinuationExportWrapper<C>(continuationExport.Index);
                    return continationWrapper.Execute;

                default:
                    throw new ArgumentException("Could not extract handler from: " + operation);
            }
        }

        public override IOperation ExecuteSync(C context)
        {
            IOperation next = null;

            foreach (var operation in operationSequence)
            {
                if (Runtime.IsEvaluationDirty(context))
                    Runtime.ClearEvaluatedFlags(context);

                next = operation(context);

                if (next == null)
                    return null;
            }

            return next;
        }
    }
}
