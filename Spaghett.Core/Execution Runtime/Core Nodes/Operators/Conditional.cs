using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Conditional")]
    public class ValueConditional<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        [ConditionalInput]
        public ValueInput<T> OnTrue;
        [ConditionalInput]
        public ValueInput<T> OnFalse;

        public ValueInput<bool> Condition;

        protected override T Compute(ExecutionContext context)
        {
            if (Condition.ReadValue(context))
                return OnTrue.Evaluate(context);
            else
                return OnFalse.Evaluate(context);
        }
    }

    [NodeOverload("Core.Conditional")]
    public class ObjectConditional<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        [ConditionalInput]
        public ObjectInput<T> OnTrue;
        [ConditionalInput]
        public ObjectInput<T> OnFalse;

        public ValueInput<bool> Condition;

        protected override T Compute(ExecutionContext context)
        {
            if (Condition.ReadValue(context))
                return OnTrue.Evaluate(context);
            else
                return OnFalse.Evaluate(context);
        }
    }
}
