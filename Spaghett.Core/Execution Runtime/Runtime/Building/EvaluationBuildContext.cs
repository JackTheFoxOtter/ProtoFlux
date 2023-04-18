using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class EvaluationBuildContext<C>
        where C : ExecutionContext
    {
        HashSet<IExecutionNode<C>> evaluatedNodes = new HashSet<IExecutionNode<C>>();

        public bool MarkEvaluated(IExecutionNode<C> node) => !evaluatedNodes.Add(node);
        public void ClearEvaluated() => evaluatedNodes.Clear();
    }
}
