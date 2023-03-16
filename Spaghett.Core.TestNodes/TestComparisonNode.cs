using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestComparisonNode : ValueFunctionNode<ExecutionContext, bool>
    {
        public ValueArgument<float> A;
        public ValueArgument<float> B;

        protected override bool Compute(ExecutionContext context)
        {
            var _a = A.ReadValue(context);
            var _b = B.ReadValue(context);

            return _a > _b;
        }
    }
}
