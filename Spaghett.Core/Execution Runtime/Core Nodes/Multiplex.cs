using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Multiplex")]
    public class ValueMultiplex<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        public readonly ValueInputList<T> Inputs;
        public ValueInput<int> Index;

        public readonly ValueOutput<T> Output;
        public readonly ValueOutput<int> InputCount;

        protected override void Compute(ExecutionContext context)
        {
            var _index = Index.ReadValue(context);

            Output.Write(Inputs.ReadValue(_index, context), context);
            InputCount.Write(Inputs.Count, context);
        }
    }

    [NodeOverload("Core.Multiplex")]
    public class ObjectMultiplex<T> : VoidNode<ExecutionContext>
    {
        public readonly ObjectInputList<T> Inputs;
        public ObjectInput<int> Index;

        public readonly ObjectOutput<T> Output;
        public readonly ValueOutput<int> InputCount;

        protected override void Compute(ExecutionContext context)
        {
            var _index = Index.ReadObject(context);

            Output.Write(Inputs.ReadObject(_index, context), context);
            InputCount.Write(Inputs.Count, context);
        }
    }
}
