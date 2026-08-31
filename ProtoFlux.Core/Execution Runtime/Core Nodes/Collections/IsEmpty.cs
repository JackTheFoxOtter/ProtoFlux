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
    [NodeName("IsEmpty")]
    [NodeOverload("Core.Collections.IsEmpty")]
    public class IsEmpty<TCollection> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : ICollection
    {
        public ObjectArgument<TCollection> Collection;

        protected override bool Compute(ExecutionContext context) => (Collection.ReadObject(context)?.Count ?? 0) == 0;
    }

    [NodeCategory("Collections")]
    [NodeName("IsEmpty")]
    [NodeOverload("Core.Collections.IsEmpty")]
    public class IsEmpty<TCollection, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : ICollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;

        protected override bool Compute(ExecutionContext context) => (Collection.ReadObject(context)?.Count ?? 0) == 0;
    }

    [NodeCategory("Collections")]
    [NodeName("IsEmpty")]
    [NodeOverload("Core.Collections.IsEmpty")]
    public class ReadOnlyIsEmpty<TCollection, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : IReadOnlyCollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;

        protected override bool Compute(ExecutionContext context) => (Collection.ReadObject(context)?.Count ?? 0) == 0;
    }
}
