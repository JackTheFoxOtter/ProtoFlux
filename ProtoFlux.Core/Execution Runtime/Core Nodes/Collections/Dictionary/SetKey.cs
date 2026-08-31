using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Set")]
    [NodeOverload("Core.Collections.SetKey")]
    public class SetValueWithValueKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
        where TValue : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ValueInput<TKey> Key;
        public ValueInput<TValue> Value;

        public Continuation OnSet;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);
            var value = Value.Evaluate(context);

            dictionary[key] = value;

            return OnSet.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Set")]
    [NodeOverload("Core.Collections.SetKey")]
    public class SetValueWithObjectKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TValue : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ObjectInput<TKey> Key;
        public ValueInput<TValue> Value;

        public Continuation OnSet;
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

            dictionary[key] = value;

            return OnSet.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Set")]
    [NodeOverload("Core.Collections.SetKey")]
    public class SetObjectWithValueKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
    {
        public ObjectInput<TDictionary> Dictionary;
        public ValueInput<TKey> Key;
        public ObjectInput<TValue> Value;

        public Continuation OnSet;
        public Continuation OnFail;

        protected override IOperation Run(ExecutionContext context)
        {
            var dictionary = Dictionary.Evaluate(context);

            if (dictionary == null || dictionary.IsReadOnly)
                return OnFail.Target;

            var key = Key.Evaluate(context);
            var value = Value.Evaluate(context);

            dictionary[key] = value;

            return OnSet.Target;
        }
    }


    [NodeCategory("Collections")]
    [NodeName("Set")]
    [NodeOverload("Core.Collections.SetKey")]
    public class SetObjectWithObjectKey<TDictionary, TKey, TValue> : ActionNode<ExecutionContext>
        where TDictionary : IDictionary<TKey, TValue>
    {
        public ObjectInput<TDictionary> Dictionary;
        public ObjectInput<TKey> Key;
        public ObjectInput<TValue> Value;

        public Continuation OnSet;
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

            dictionary[key] = value;

            return OnSet.Target;
        }
    }
}
