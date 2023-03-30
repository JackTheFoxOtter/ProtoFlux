using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class TestWriteOutputNode<T> : ActionNode<ExecutionContext>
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
