using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    static class RemoveAllHelper
    {
        public static int RemoveAll<T>(this IList<T> collection, T value)
        {
            // Optimized version for lists
            if (collection is List<T> list)
                return list.RemoveAll(value);

            int removedCount = 0;

            // Remove from the end, because this minimizes number of shifts that need to occur
            for(int i = collection.Count - 1; i >= 0; i--)
            {
                var element = collection[i];

                if(EqualityComparer<T>.Default.Equals(element, value))
                {
                    collection.RemoveAt(i);
                    removedCount++;
                }
            }

            return removedCount;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("RemoveAll")]
    [NodeOverload("Core.Collections.RemoveAll")]
    public class RemoveAllValue<TCollection, TValue> : ActionNode<ExecutionContext>
        where TValue : unmanaged
        where TCollection : IList<TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public readonly ValueOutput<int> RemovedCount;

        public ValueInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var value = Element.Evaluate(context);

            int removedCount = collection.RemoveAll(value);

            RemovedCount.Write(removedCount, context);

            return OnRemoved.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("RemoveAll")]
    [NodeOverload("Core.Collections.RemoveAll")]
    public class RemoveAllObject<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : IList<TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public readonly ValueOutput<int> RemovedCount;

        public ObjectInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var value = Element.Evaluate(context);

            int removedCount = collection.RemoveAll(value);

            RemovedCount.Write(removedCount, context);

            return OnRemoved.Target;
        }
    }
}
