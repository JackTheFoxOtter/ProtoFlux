using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal class OperationSequence<C>
        where C : ExecutionContext
    {
        public ExecutionRuntime<C> Runtime { get; private set; }
        IOperation origin;
        List<ExecutionOperationHandler<C>> operationSequence = new List<ExecutionOperationHandler<C>>();

        public OperationSequence(ExecutionRuntime<C> runtime, IOperation origin)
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

        void BuildRecursive(IOperation action)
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
                    BuildRecursive(target);
            }
        }

        ExecutionOperationHandler<C> GetHandler(IOperation action)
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

        internal void Execute(C context)
        {
            foreach (var operation in operationSequence)
            {
                if(context.Continuation != null)
                {
                    // must execute the continuation first
                    var _continuation = context.Continuation;

                    context.Continuation = null;

                    Runtime.ExecuteSequence(_continuation, context);
                }

                if (Runtime.IsEvaluationDirty(context))
                    Runtime.ClearEvaluatedFlags(context);

                operation(context);

                if (context.Break)
                {
                    // Clear the break
                    context.Break = false;
                    break;
                }
            }
        }
    }
}
