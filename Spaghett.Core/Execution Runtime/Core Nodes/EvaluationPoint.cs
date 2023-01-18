using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.EvaluationPoint")]
    public class ValueEvaluationPoint<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        [ConditionalInput]
        public ValueInput<T> Input;
    }

    [NodeOverload("Core.EvaluationPoint")]
    public class ObjectEvaluationPoint<T> : VoidNode<ExecutionContext>
    {
        [ConditionalInput]
        public ObjectInput<T> Input;
    }
}
