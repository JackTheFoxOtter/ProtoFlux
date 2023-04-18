using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class TestWriteValueOutputNode<T> : ActionNode<ExecutionContext>
        where T : unmanaged
    {
        public ValueInput<T> Input;
        public readonly ValueOutput<T> Output;

        protected override IOperation Run(ExecutionContext context)
        {
            Output.Write(Input.Evaluate(context), context);
            return null;
        }
    }

    public class TestWriteObjectOutputNode<T> : ActionNode<ExecutionContext>
    {
        public ObjectInput<T> Input;
        public readonly ObjectOutput<T> Output;

        protected override IOperation Run(ExecutionContext context)
        {
            Output.Write(Input.Evaluate(context), context);
            return null;
        }
    }
}
