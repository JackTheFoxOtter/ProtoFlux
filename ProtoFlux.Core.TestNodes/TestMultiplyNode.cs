using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestMultiplyNode : ValueFunctionNode<ExecutionContext, float>
    {
        public ValueArgument<float> A;
        public ValueArgument<float> B;

        protected override float Compute(ExecutionContext context)
        {
            var _a = A.ReadValue(context);
            var _b = B.ReadValue(context);

            return _a * _b;
        }
    }
}
