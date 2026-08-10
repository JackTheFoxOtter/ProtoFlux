using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Remove")]
    [NodeOverload("Core.Collections.Remove")]
    public class RemoveValue<TCollection, TValue> : ActionNode<ExecutionContext>
        where TValue : unmanaged
        where TCollection : IList<TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public ValueInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var value = Element.Evaluate(context);

            if (collection.Remove(value))
                return OnRemoved.Target;
            else
                return OnFail.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Remove")]
    [NodeOverload("Core.Collections.Remove")]
    public class RemoveObject<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : IList<TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public ObjectInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var value = Element.Evaluate(context);

            if (collection.Remove(value))
                return OnRemoved.Target;
            else
                return OnFail.Target;
        }
    }
}
