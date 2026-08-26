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
    [NodeName("Clear")]
    [NodeOverload("Core.Collections.Clear")]
    public class Clear<TCollection> : ActionNode<ExecutionContext>
        where TCollection : IList
    {
        public Continuation OnCleared;
        public Continuation OnFail;

        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            collection.Clear();

            return OnCleared.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Clear")]
    [NodeOverload("Core.Collections.Clear")]
    public class Clear<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : ICollection<TValue>
    {
        public Continuation OnCleared;
        public Continuation OnFail;

        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            collection.Clear();

            return OnCleared.Target;
        }
    }
}
