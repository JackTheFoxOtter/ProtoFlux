using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestStringLength : ValueFunctionNode<ExecutionContext, int>
    {
        public ObjectArgument<string> String;

        protected override int Compute(ExecutionContext context) => String.ReadObject(context)?.Length ?? -1;
    }
}
