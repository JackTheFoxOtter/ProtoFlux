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
    [NodeName("RemoveAt")]
    [NodeOverload("Core.Collections.RemoveAt")]
    public class RemoveAt<TCollection> : ActionNode<ExecutionContext>
        where TCollection : IList
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public ValueInput<int> Index;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var index = Index.Evaluate(context);

            if (index < 0 || index >= collection.Count)
                return OnFail.Target;

            collection.RemoveAt(index);

            return OnRemoved.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("RemoveAt")]
    [NodeOverload("Core.Collections.RemoveAt")]
    public class RemoveAt<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : IList<TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnFail;

        public ValueInput<int> Index;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var index = Index.Evaluate(context);

            if (index < 0 || index >= collection.Count)
                return OnFail.Target;

            collection.RemoveAt(index);

            return OnRemoved.Target;
        }
    }
}
