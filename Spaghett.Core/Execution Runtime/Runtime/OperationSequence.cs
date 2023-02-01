using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal class SyncOperationSequence<C>
        where C : ExecutionContext
    {
        public ExecutionRuntime<C> Runtime { get; private set; }
        ISyncOperation origin;
        List<ExecutionOperationHandler<C>> operationSequence = new List<ExecutionOperationHandler<C>>();

        public SyncOperationSequence(ExecutionRuntime<C> runtime, ISyncOperation origin)
        {
            this.Runtime = runtime;
            this.origin = origin;
        }

        internal void Build()
        {
            BuildRecursive(origin);

            // Check if the last one is impulse export and mark it as last appropriatelly
            // This allows impulse exports to be handled more efficiently as continuations, instead of recursive calls
            var lastEntry = operationSequence[operationSequence.Count - 1];

            if (lastEntry.Target is ImpulseExportWrapper<C> impulseExport)
                impulseExport.IsLast = true;
        }

        void BuildRecursive(ISyncOperation action)
        {
            operationSequence.Add(GetHandler(action));

            var node = action.OwnerNode;

            // it's likely an impulse export
            if (node == null)
                return;

            if (!node.HasSingleContinuation)
                return;

            for(int i = 0; i < node.FixedImpulseCount; i++)
            {
                // Calls can never be sequenced 
                if (node.GetImpulseType(i) == ImpulseType.Call)
                    continue;

                // automatically sequence any implicit impulse targets
                var target = node.GetImpulseTarget(i);

                if (target != null)
                {
                    if(target is ISyncOperation syncOperation)
                        BuildRecursive(syncOperation);
                    else
                        throw new NotImplementedException($"Unsupported operation type: " + target.GetType());
                }
            }
        }

        ExecutionOperationHandler<C> GetHandler(ISyncOperation action)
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

        internal IOperation Execute(C context)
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
