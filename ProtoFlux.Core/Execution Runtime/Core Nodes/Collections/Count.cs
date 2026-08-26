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
    [NodeName("Count")]
    [NodeOverload("Core.Collections.Count")]
    public class Count<TCollection> : ValueFunctionNode<ExecutionContext, int>
        where TCollection : ICollection
    {
        public ObjectArgument<TCollection> Collection;

        protected override int Compute(ExecutionContext context) => Collection.ReadObject(context)?.Count ?? 0;
    }

    [NodeCategory("Collections")]
    [NodeName("Count")]
    [NodeOverload("Core.Collections.Count")]
    public class Count<TCollection, TValue> : ValueFunctionNode<ExecutionContext, int>
        where TCollection : ICollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;

        protected override int Compute(ExecutionContext context) => Collection.ReadObject(context)?.Count ?? 0;
    }

    [NodeCategory("Collections")]
    [NodeName("Count")]
    [NodeOverload("Core.Collections.Count")]
    public class ReadOnlyCount<TCollection, TValue> : ValueFunctionNode<ExecutionContext, int>
        where TCollection : IReadOnlyCollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;

        protected override int Compute(ExecutionContext context) => Collection.ReadObject(context)?.Count ?? 0;
    }
}
