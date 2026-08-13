using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Contains")]
    [NodeOverload("Core.Collections.Contains")]
    public class ContainsValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : ICollection<TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<TValue> Value;

        protected override bool Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadValue(context);

            return collection.Contains(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Contains")]
    [NodeOverload("Core.Collections.Contains")]
    public class ContainsObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, bool>
        where TCollection : ICollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ObjectArgument<TValue> Value;

        protected override bool Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadObject(context);

            return collection.Contains(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Contains")]
    [NodeOverload("Core.Collections.Contains")]
    public class ReadOnlyContainsValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TCollection : IReadOnlyCollection<TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<TValue> Value;

        protected override bool Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadValue(context);

            return collection.Contains(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Contains")]
    [NodeOverload("Core.Collections.Contains")]
    public class ReadonlyContainsObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, bool>
        where TCollection : IReadOnlyCollection<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ObjectArgument<TValue> Value;

        protected override bool Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadObject(context);

            return collection.Contains(value);
        }
    }
}
