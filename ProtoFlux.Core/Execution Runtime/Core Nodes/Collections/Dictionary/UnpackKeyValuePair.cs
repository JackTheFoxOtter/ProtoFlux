using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Unpack")]
    [NodeOverload("Core.Collections.UnpackKeyValuePair")]
    public class UnpackValueKeyValueValuePair<TKey, TValue> : VoidNode<ExecutionContext>
        where TKey : unmanaged
        where TValue : unmanaged
    {
        public ValueArgument<KeyValuePair<TKey, TValue>> Pair;

        public readonly ValueOutput<TKey> Key;
        public readonly ValueOutput<TValue> Value;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var pair = Pair.ReadValue(context);

            Key.Write(pair.Key, context);
            Value.Write(pair.Value, context);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Unpack")]
    [NodeOverload("Core.Collections.UnpackKeyValuePair")]
    public class UnpackObjectKeyValueValuePair<TKey, TValue> : VoidNode<ExecutionContext>
        where TValue : unmanaged
    {
        public ObjectArgument<KeyValuePair<TKey, TValue>> Pair;

        public readonly ObjectOutput<TKey> Key;
        public readonly ValueOutput<TValue> Value;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var pair = Pair.ReadObject(context);

            Key.Write(pair.Key, context);
            Value.Write(pair.Value, context);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Unpack")]
    [NodeOverload("Core.Collections.UnpackKeyValuePair")]
    public class UnpackObjectKeyObjectValuePair<TKey, TValue> : VoidNode<ExecutionContext>
    {
        public ObjectArgument<KeyValuePair<TKey, TValue>> Pair;

        public readonly ObjectOutput<TKey> Key;
        public readonly ObjectOutput<TValue> Value;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var pair = Pair.ReadObject(context);

            Key.Write(pair.Key, context);
            Value.Write(pair.Value, context);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Unpack")]
    [NodeOverload("Core.Collections.UnpackKeyValuePair")]
    public class UnpackValueKeyObjectValuePair<TKey, TValue> : VoidNode<ExecutionContext>
        where TKey : unmanaged
    {
        public ObjectArgument<KeyValuePair<TKey, TValue>> Pair;

        public readonly ValueOutput<TKey> Key;
        public readonly ObjectOutput<TValue> Value;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var pair = Pair.ReadObject(context);

            Key.Write(pair.Key, context);
            Value.Write(pair.Value, context);
        }
    }
}
