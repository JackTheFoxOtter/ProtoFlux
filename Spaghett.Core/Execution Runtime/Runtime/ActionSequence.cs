using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal class ActionSequence<C>
        where C : ExecutionContext
    {
        public ExecutionRuntime<C> Runtime { get; private set; }
        IAction origin;
        List<ExecutionActionHandler<C>> actionSequence = new List<ExecutionActionHandler<C>>();

        public ActionSequence(ExecutionRuntime<C> runtime, IAction origin)
        {
            this.Runtime = runtime;
            this.origin = origin;
        }

        internal void Build()
        {
            BuildRecursive(origin);

            // Check if the last one is impulse export and mark it as last appropriatelly
            // This allows impulse exports to be handled more efficiently as continuations, instead of recursive calls
            var lastEntry = actionSequence[actionSequence.Count - 1];

            if (lastEntry.Target is ImpulseExportWrapper<C> impulseExport)
                impulseExport.IsLast = true;
        }

        void BuildRecursive(IAction action)
        {
            actionSequence.Add(GetHandler(action));

            var node = action.OwnerNode;

            // it's likely an impulse export
            if (node == null)
                return;

            for(int i = 0; i < node.FixedImpulseCount; i++)
            {
                if (!node.IsImpulseImplicit(i))
                    continue;

                // automatically sequence any implicit impulse targets
                var target = node.GetImpulseTarget(i);

                if (target != null)
                    BuildRecursive(target);
            }
        }

        ExecutionActionHandler<C> GetHandler(IAction action)
        {
            switch(action)
            {
                case Spaghett.Core.Action nodeAction:
                    return ((IExecutionNode)nodeAction.OwnerNode).GetActionHandler<C>(nodeAction.Index);

                case ActionList.Action listAction:
                    return ((IExecutionNode)listAction.OwnerNode).GetDynamicActionHandler<C>(listAction.List.Index, listAction.Index);

                case IExecutionActionNode selfActionNode:
                    return selfActionNode.GetHandler<C>();

                case ImpulseExport export:
                    var wrapper = new ImpulseExportWrapper<C>(export.Index);
                    return wrapper.Execute;

                default:
                    throw new ArgumentException("Could not extract handler from: " + action);
            }
        }

        internal void Execute(C context)
        {
            foreach (var action in actionSequence)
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

                action(context);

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
