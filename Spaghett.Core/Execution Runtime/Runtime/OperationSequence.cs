using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    internal abstract class OperationSequence<C, O, H>
        where C : ExecutionContext
        where O : IOperation
        where H : Delegate
    {
        public ExecutionRuntime<C> Runtime { get; private set; }
        O origin;
        protected List<H> operationSequence { get; private set; } = new List<H>();

        public OperationSequence(ExecutionRuntime<C> runtime, O origin)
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

        void BuildRecursive(O action)
        {
            operationSequence.Add(GetHandler(action));

            var node = action.OwnerNode;

            // it's likely an impulse export
            if (node == null)
                return;

            if (!node.HasSingleContinuation)
                return;

            for (int i = 0; i < node.FixedImpulseCount; i++)
            {
                // Calls can never be sequenced 
                if (node.GetImpulseType(i) == ImpulseType.Call)
                    continue;

                // automatically sequence any implicit impulse targets
                var target = node.GetImpulseTarget(i);

                if (target != null)
                {
                    if (target is O operation)
                        BuildRecursive(operation);
                    else
                        throw new NotImplementedException($"Unsupported operation type: " + target.GetType());
                }
            }
        }

        protected abstract H GetHandler(O operation);

        internal abstract IOperation Execute(C context);
    }
}
