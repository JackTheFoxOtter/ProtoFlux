using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("[i]")]
    [NodeOverload("Core.Collections.GetAt")]
    public class GetAtValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, TValue>
        where TCollection : IList<TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<int> Index;

        protected override TValue Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var index = Index.ReadValue(context);

            if (index < 0 || index >= collection.Count)
                return default;

            return collection[index];
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[i]")]
    [NodeOverload("Core.Collections.GetAt")]
    public class GetAtObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, TValue>
        where TCollection : IList<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<int> Index;

        protected override TValue Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var index = Index.ReadValue(context);

            if (index < 0 || index >= collection.Count)
                return default;

            return collection[index];
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[i]")]
    [NodeOverload("Core.Collections.GetAt")]
    public class ReadOnlyGetAtValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, TValue>
    where TCollection : IReadOnlyList<TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<int> Index;

        protected override TValue Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var index = Index.ReadValue(context);

            if (index < 0 || index >= collection.Count)
                return default;

            return collection[index];
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[i]")]
    [NodeOverload("Core.Collections.GetAt")]
    public class ReadOnlyGetAtObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, TValue>
        where TCollection : IReadOnlyList<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<int> Index;

        protected override TValue Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var index = Index.ReadValue(context);

            if (index < 0 || index >= collection.Count)
                return default;

            return collection[index];
        }
    }
}
