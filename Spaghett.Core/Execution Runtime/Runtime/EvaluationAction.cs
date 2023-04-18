using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal readonly struct EvaluationAction<C>
        where C : ExecutionContext
    {
        public readonly short[] stackLayout;
        public readonly short valueSize;
        public readonly short objectSize;
        public readonly IExecutionNode<C> node;

        public EvaluationAction(IExecutionNode<C> node, short[] stackLayout, short valueSize, short objectSize)
        {
            this.node = node;
            this.stackLayout = stackLayout;
            this.valueSize = valueSize;
            this.objectSize = objectSize;
        }

        public EvaluationAction(IExecutionNode<C> node)
        {
            this.node = node;
            this.stackLayout = null;
            this.valueSize = 0;
            this.objectSize = 0;
        }

        public override string ToString() => $"Eval: {node}. ValueSize: {valueSize}, ObjectSize: {objectSize}, Stack: {string.Join(", ", stackLayout ?? new short[0])}";
    }
}
