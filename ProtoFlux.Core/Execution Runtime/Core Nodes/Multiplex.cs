using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeOverload("Core.Multiplex")]
    public class ValueMultiplex<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        public readonly ValueInputList<T> Inputs;
        public ValueArgument<int> Index;

        public readonly ValueOutput<T> Output;
        public readonly ValueOutput<int> InputCount;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var _index = Index.ReadValue(context);

            if (_index >= 0 && _index < Inputs.Count)
                Output.Write(Inputs.Evaluate(_index, context), context);
            else
                Output.Write(default, context);

            InputCount.Write(Inputs.Count, context);
        }
    }

    [NodeCategory("Core")]
    [NodeOverload("Core.Multiplex")]
    public class ObjectMultiplex<T> : VoidNode<ExecutionContext>
    {
        public readonly ObjectInputList<T> Inputs;
        public ValueArgument<int> Index;

        public readonly ObjectOutput<T> Output;
        public readonly ValueOutput<int> InputCount;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var _index = Index.ReadValue(context);

            if (_index >= 0 && _index < Inputs.Count)
                Output.Write(Inputs.Evaluate(_index, context), context);
            else
                Output.Write(default, context);

            InputCount.Write(Inputs.Count, context);
        }
    }
}
