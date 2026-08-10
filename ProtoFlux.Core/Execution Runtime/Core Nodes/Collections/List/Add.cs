using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Add")]
    [NodeOverload("Core.Collections.Add")]
    public class AddValueElement<TCollection, TValue> : ActionNode<ExecutionContext>
        where TValue : unmanaged
        where TCollection : IList<TValue>
    {
        public Continuation OnAdded;
        public Continuation OnFail;

        public ValueInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            collection.Add(Element.Evaluate(context));

            return OnAdded.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Add")]
    [NodeOverload("Core.Collections.Add")]
    public class AddObjectElement<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : IList<TValue>
    {
        public Continuation OnAdded;
        public Continuation OnFail;

        public ObjectInput<TValue> Element;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            collection.Add(Element.Evaluate(context));

            return OnAdded.Target;
        }
    }
}
