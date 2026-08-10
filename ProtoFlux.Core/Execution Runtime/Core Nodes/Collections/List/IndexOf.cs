using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("IndexOf")]
    [NodeOverload("Core.Collections.IndexOf")]
    public class IndexOfValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, int>
        where TCollection : IList<TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<TValue> Value;

        protected override int Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadValue(context);

            return collection.IndexOf(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("IndexOf")]
    [NodeOverload("Core.Collections.IndexOf")]
    public class IndexOfObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, int>
        where TCollection : IList<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ObjectArgument<TValue> Value;

        protected override int Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadObject(context);

            return collection.IndexOf(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("IndexOf")]
    [NodeOverload("Core.Collections.IndexOf")]
    public class ReadOnlyIndexOfValue<TCollection, TValue> : ValueFunctionNode<ExecutionContext, int>
    where TCollection : IReadOnlyList<TValue>
    where TValue : unmanaged
    {
        public ObjectArgument<TCollection> Collection;
        public ValueArgument<TValue> Value;

        protected override int Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadValue(context);

            for (int i = 0; i < collection.Count; i++)
                if (EqualityComparer<TValue>.Default.Equals(collection[i], value))
                    return i;

            return -1;
            //return collection.IndexOf(value);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("IndexOf")]
    [NodeOverload("Core.Collections.IndexOf")]
    public class ReadOnlyIndexOfObject<TCollection, TValue> : ObjectFunctionNode<ExecutionContext, int>
        where TCollection : IReadOnlyList<TValue>
    {
        public ObjectArgument<TCollection> Collection;
        public ObjectArgument<TValue> Value;

        protected override int Compute(ExecutionContext context)
        {
            var collection = Collection.ReadObject(context);

            if (collection == null)
                return default;

            var value = Value.ReadObject(context);

            for (int i = 0; i < collection.Count; i++)
                if (EqualityComparer<TValue>.Default.Equals(collection[i], value))
                    return i;

            return -1;
            //return collection.IndexOf(value);
        }
    }
}
