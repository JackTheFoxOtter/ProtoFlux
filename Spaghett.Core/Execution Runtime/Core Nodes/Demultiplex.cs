using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Demultiplex")]
    public class ValueDemultiplex<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Value;
        public ValueInput<T> DefaultValue;
        public ValueInput<int> Index;

        public readonly ValueOutputList<T> ValueOutputs;

        protected override void Compute(ExecutionContext context)
        {
            var _value = Value.ReadValue(context);
            var _default = DefaultValue.ReadValue(context);
            var _index = Index.ReadValue(context);

            for (int i = 0; i < ValueOutputs.Count; i++)
                ValueOutputs.GetOutput(i).Write(i == _index ? _value : _default, context);
        }
    }

    [NodeOverload("Core.Demultiplex")]
    public class ObjectDemultiplex<T> : VoidNode<ExecutionContext>
    {
        public ObjectInput<T> Value;
        public ObjectInput<T> DefaultValue;
        public ValueInput<int> Index;

        public readonly ObjectOutputList<T> ValueOutputs;

        protected override void Compute(ExecutionContext context)
        {
            var _value = Value.ReadObject(context);
            var _default = DefaultValue.ReadObject(context);
            var _index = Index.ReadValue(context);

            for (int i = 0; i < ValueOutputs.Count; i++)
                ValueOutputs.GetOutput(i).Write(i == _index ? _value : _default, context);
        }
    }
}
