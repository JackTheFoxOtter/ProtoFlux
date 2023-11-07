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
        public readonly IExecutionNode<C> node;
        public readonly ExecutionContext.StackLayout stackLayout;

        public EvaluationAction(IExecutionNode<C> node, short[] stackLayout, short valueSize, short objectSize)
        {
            this.node = node;
            this.stackLayout = new ExecutionContext.StackLayout(stackLayout, valueSize, objectSize);
        }

        public EvaluationAction(IExecutionNode<C> node)
        {
            this.node = node;
            this.stackLayout = default;
        }

        public override string ToString() => $"Eval: {node}. StackLayout: {stackLayout}";
    }
}
