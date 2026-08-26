using ProtoFlux.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("IsReadOnly")]
    [NodeOverload("Core.Collections.IsReadOnly")]
    public class IsReadOnly<TCollection, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : ICollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;

        protected override bool Compute(ExecutionContext context) => Collection.ReadObject(context)?.IsReadOnly ?? false;
    }
}
