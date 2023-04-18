using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class TestToStringNode<T> : ObjectFunctionNode<ExecutionContext, string>
    {
        public ObjectArgument<T> Input;

        protected override string Compute(ExecutionContext context) => Input.ReadObject(context)?.ToString();
    }
}
