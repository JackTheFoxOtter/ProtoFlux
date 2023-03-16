using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestStringConcatNode : ObjectFunctionNode<ExecutionContext, string>
    {
        public ObjectArgument<string> A;
        public ObjectArgument<string> B;

        protected override string Compute(ExecutionContext context) => A.ReadObject(context) + B.ReadObject(context);
    }
}
