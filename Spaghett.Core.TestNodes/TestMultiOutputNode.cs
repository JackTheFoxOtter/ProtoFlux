using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestMultiOutputNode : VoidNode<ExecutionContext>
    {
        public const float A_FACTOR = 0.5f;
        public const float B_FACTOR = 2f;

        public ValueArgument<float> N;

        public readonly ValueOutput<float> A;
        public readonly ValueOutput<float> B;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            var input = N.ReadValue(context);

            A.Write(input * A_FACTOR, context);
            B.Write(input * B_FACTOR, context);
        }
    }
}
