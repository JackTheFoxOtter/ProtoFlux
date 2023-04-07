using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestAndNode : ValueFunctionNode<ExecutionContext, bool>
    {
        public ValueArgument<bool> A;
        public ValueArgument<bool> B;

        protected override bool Compute(ExecutionContext context) => A.ReadValue(context) & B.ReadValue(context);
    }
}
