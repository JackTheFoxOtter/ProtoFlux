using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.NullCoalescing")]
    public class NullCoalescing<T> : ObjectFunctionNode<ExecutionContext, T>
        where T : class
    {
        public ObjectInput<T> A;
        [ConditionalInput]
        public ObjectInput<T> B;

        protected override T Compute(ExecutionContext context)
        {
            var _a = A.ReadObject(context);

            if (_a != null)
                return _a;

            return B.Evaluate(context);
        }
    }

    [NodeOverload("Core.MultiNullCoalescing")]
    public class MultiNullCoalescing<T> : ObjectFunctionNode<ExecutionContext, T>
        where T : class
    {
        [ConditionalInput]
        public readonly ObjectInputList<T> Operands;

        protected override T Compute(ExecutionContext context)
        {
            for(int i = 0; i < Operands.Count; i++)
            {
                var o = Operands.Evaluate(i, context);

                if (o != null)
                    return o;
            }

            return null;
        }
    }
}
