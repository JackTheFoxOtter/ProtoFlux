using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("Contains Key")]
    [NodeOverload("Core.Collections.ContainsKey")]
    public class ContainsValueKey<TDictionary, TKey, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TDictionary : IDictionary<TKey, TValue>
        where TKey : unmanaged
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ValueArgument<TKey> Key;

        protected override bool Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return false;

            var key = Key.ReadValue(context);

            return dictionary.ContainsKey(key);
        }
    }

    [NodeCategory("Collections")]
    [NodeName("Contains Key")]
    [NodeOverload("Core.Collections.ContainsKey")]
    public class ContainsObjectKey<TDictionary, TKey, TValue> : ValueFunctionNode<ExecutionContext, bool>
        where TDictionary : IDictionary<TKey, TValue>
    {
        public ObjectArgument<TDictionary> Dictionary;
        public ObjectArgument<TKey> Key;

        protected override bool Compute(ExecutionContext context)
        {
            var dictionary = Dictionary.ReadObject(context);

            if (dictionary == null)
                return false;

            var key = Key.ReadObject(context);

            if (key == null)
                return false;

            return dictionary.ContainsKey(key);
        }
    }
}
