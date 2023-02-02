using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal class SyncOperationSequence<C> : OperationSequence<C, ISyncOperation, ExecutionOperationHandler<C>>
        where C : ExecutionContext
    {
        public SyncOperationSequence(ExecutionRuntime<C> runtime, ISyncOperation origin) : base(runtime, origin)
        {
        }

        protected override ExecutionOperationHandler<C> GetHandler(ISyncOperation action)
        {
            switch(action)
            {
                case Spaghett.Core.Operation nodeOperation:
                    return ((IExecutionNode)nodeOperation.OwnerNode).GetOperationHandler<C>(nodeOperation.Index);

                case OperationList.Operation listOperation:
                    return ((IExecutionNode)listOperation.OwnerNode).GetDynamicOperationHandler<C>(listOperation.List.Index, listOperation.Index);

                case IExecutionOperationNode selfOperationNode:
                    return selfOperationNode.GetHandler<C>();

                case ImpulseExport export:
                    var wrapper = new ImpulseExportWrapper<C>(export.Index);
                    return wrapper.Execute;

                default:
                    throw new ArgumentException("Could not extract handler from: " + action);
            }
        }

        internal override IOperation Execute(C context)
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
