using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("[key]")]
    [NodeOverload("Core.Collections.GetKey")]
    public class GetValueWithValueKey<TDictionary, TKey, TValue> : ValueFunctionNode<ExecutionContext, TValue>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
        where TValue : unmanaged
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ValueArgument<TKey> Key;

        protected override TValue Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return default;

            var key = Key.ReadValue(context);

            if (dictionary.TryGetValue(key, out var value))
                return value;

            return default;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[key]")]
    [NodeOverload("Core.Collections.GetKey")]
    public class GetValueWithObjectKey<TDictionary, TKey, TValue> : ValueFunctionNode<ExecutionContext, TValue>
        where TDictionary : IDictionary<TKey, TValue>
        where TValue : unmanaged
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ObjectArgument<TKey> Key;

        protected override TValue Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return default;

            var key = Key.ReadObject(context);

            if (key == null)
                return default;

            if (dictionary.TryGetValue(key, out var value))
                return value;

            return default;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[key]")]
    [NodeOverload("Core.Collections.GetKey")]
    public class GetObjectWithValueKey<TDictionary, TKey, TValue> : ObjectFunctionNode<ExecutionContext, TValue>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ValueArgument<TKey> Key;

        protected override TValue Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return default;

            var key = Key.ReadValue(context);

            if (dictionary.TryGetValue(key, out var value))
                return value;

            return default;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("[key]")]
    [NodeOverload("Core.Collections.GetKey")]
    public class GetObjectWithObjectKey<TDictionary, TKey, TValue> : ObjectFunctionNode<ExecutionContext, TValue>
        where TDictionary : IDictionary<TKey, TValue>
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ObjectArgument<TKey> Key;

        protected override TValue Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return default;

            var key = Key.ReadObject(context);

            if (key == null)
                return default;

            if (dictionary.TryGetValue(key, out var value))
                return value;

            return default;
        }
    }
}
