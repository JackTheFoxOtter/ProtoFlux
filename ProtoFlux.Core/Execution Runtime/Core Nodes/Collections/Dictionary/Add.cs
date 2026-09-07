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
    [NodeOverload("Core.Collections.AddKey")]
    public class AddValueWithValueKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
        where TValue : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ValueInput<TKey> Key;
        public ValueInput<TValue> Value;

        public Continuation OnAdded;
        public Continuation OnAlreadyExists;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);
            var value = Value.Evaluate(context);

            if (dictionary.TryAdd(key, value))
                return OnAdded.Target;
            else
                return OnAlreadyExists.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Add")]
    [NodeOverload("Core.Collections.AddKey")]
    public class AddValueWithObjectKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TValue : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ObjectInput<TKey> Key;
        public ValueInput<TValue> Value;

        public Continuation OnAdded;
        public Continuation OnAlreadyExists;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);

            if (key == null)
                return OnFail.Target;

            var value = Value.Evaluate(context);

            if (dictionary.TryAdd(key, value))
                return OnAdded.Target;
            else
                return OnAlreadyExists.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Add")]
    [NodeOverload("Core.Collections.AddKey")]
    public class AddObjectWithValueKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
    where TDictionary : IDictionary<TKey, TValue>
    where TKey : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ValueInput<TKey> Key;
        public ObjectInput<TValue> Value;

        public Continuation OnAdded;
        public Continuation OnAlreadyExists;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);
            var value = Value.Evaluate(context);

            if (dictionary.TryAdd(key, value))
                return OnAdded.Target;
            else
                return OnAlreadyExists.Target;
        }
    }


    [NodeCategory("Collections")]
    [NodeName("Add")]
    [NodeOverload("Core.Collections.AddKey")]
    public class AddObjectWithObjectKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
    {
        public ObjectInput<TDictionary> Dictionary;
        public ObjectInput<TKey> Key;
        public ObjectInput<TValue> Value;

        public Continuation OnAdded;
        public Continuation OnAlreadyExists;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);

            if (key == null)
                return OnFail.Target;

            var value = Value.Evaluate(context);

            if (dictionary.TryAdd(key, value))
                return OnAdded.Target;
            else
                return OnAlreadyExists.Target;
        }
    }
}
