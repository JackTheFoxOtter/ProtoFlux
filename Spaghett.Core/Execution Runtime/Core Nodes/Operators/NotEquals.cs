using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Equals")]
    public class ValueNotEquals<T> : ValueFunctionNode<ExecutionContext, bool>
        where T : unmanaged
    {
        public ValueInput<T> A;
        public ValueInput<T> B;

        protected override bool Compute(ExecutionContext context) => !EqualityComparer<T>.Default.Equals(A.ReadValue(context), B.ReadValue(context));
    }

    [NodeOverload("Core.Equals")]
    public class ObjectNotEquals<T> : ValueFunctionNode<ExecutionContext, bool>
    {
        public ObjectInput<T> A;
        public ObjectInput<T> B;

        protected override bool Compute(ExecutionContext context) => !EqualityComparer<T>.Default.Equals(A.ReadObject(context), B.ReadObject(context));
    }
}
