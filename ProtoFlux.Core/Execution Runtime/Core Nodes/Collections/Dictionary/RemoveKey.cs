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
    [NodeName("RemoveKey")]
    [NodeOverload("Core.Collections.RemoveKey")]
    public class RemoveValueKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
    {
        public Continuation OnRemoved;
        public Continuation OnDoesNotExist;
        public Continuation OnFail;

        public ValueInput<TKey> Key;
        public ObjectInput<TDictionary> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Collection.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);

            if (dictionary.Remove(key))
                return OnRemoved.Target;
            else
                return OnDoesNotExist.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("RemoveKey")]
    [NodeOverload("Core.Collections.RemoveKey")]
    public class RemoveObjectKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
    {
        public Continuation OnRemoved;
        public Continuation OnDoesNotExist;
        public Continuation OnFail;

        public ObjectInput<TKey> Key;
        public ObjectInput<TDictionary> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Collection.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);

            if (key == null)
                return OnFail.Target;

            if (dictionary.Remove(key))
                return OnRemoved.Target;
            else
                return OnDoesNotExist.Target;
        }
    }
}
