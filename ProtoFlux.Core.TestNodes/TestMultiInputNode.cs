using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestMultiInputNode : ValueFunctionNode<ExecutionContext, float>
    {
        public readonly ArgumentList MoreInputs;
        public readonly ArgumentList EvenMoreInputs;
        public readonly ArgumentList Inputs;
        public readonly ArgumentList MoreInputsAfter;

        protected override float Compute(ExecutionContext context)
        {
            float sum = 0f;

            for (int i = 0; i < Inputs.Count; i++)
            {
                var value = Inputs.ReadValue<float>(i, context);
                sum += value;
            }

            for (int i = 0; i < MoreInputs.Count; i++)
            {
                var value = MoreInputs.ReadValue<bool>(i, context);

                if (value)
                    sum *= -1;
            }

            return sum;
        }
    }
}
