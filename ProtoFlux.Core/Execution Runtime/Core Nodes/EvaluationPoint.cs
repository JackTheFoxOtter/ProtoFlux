using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeName("Eval Point")]
    [NodeOverload("Core.EvaluationPoint")]
    public class ValueEvaluationPoint<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Input;
    }

    [NodeName("Eval Point")]
    [NodeOverload("Core.EvaluationPoint")]
    public class ObjectEvaluationPoint<T> : VoidNode<ExecutionContext>
    {
        public ObjectInput<T> Input;
    }
}
