using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestArgumentListDefaultValue : ValueFunctionNode<ExecutionContext, int>
    {
        public const int DEFAULT = 3;

        [DefaultValue(DEFAULT)]
        public readonly ValueArgumentList<int> Inputs;

        protected override int Compute(ExecutionContext context)
        {
            int sum = 0;

            for (int i = 0; i < Inputs.Count; i++)
                sum += Inputs.ReadValue<int>(i, context);

            return sum;
        }
    }

    public class TestInputListDefaultValue : ValueFunctionNode<ExecutionContext, int>
    {
        public const int DEFAULT = 3;

        [DefaultValue(DEFAULT)]
        public readonly ValueInputList<int> Inputs;

        protected override int Compute(ExecutionContext context)
        {
            int sum = 0;

            for (int i = 0; i < Inputs.Count; i++)
                sum += Inputs.Evaluate(i, context);

            return sum;
        }
    }

    public class TestArgumentListDefaultValueProperty : ValueFunctionNode<ExecutionContext, int>
    {
        public const int DEFAULT = 5;

        public readonly ValueArgumentList<int> Inputs;

        public static int InputsDefault => DEFAULT;

        protected override int Compute(ExecutionContext context)
        {
            int sum = 0;

            for (int i = 0; i < Inputs.Count; i++)
                sum += Inputs.ReadValue<int>(i, context);

            return sum;
        }
    }

    public class TestInputListDefaultValueProperty : ValueFunctionNode<ExecutionContext, int>
    {
        public const int DEFAULT = 5;

        public readonly ValueInputList<int> Inputs;

        public static int InputsDefault => DEFAULT;

        protected override int Compute(ExecutionContext context)
        {
            int sum = 0;

            for (int i = 0; i < Inputs.Count; i++)
                sum += Inputs.Evaluate(i, context);

            return sum;
        }
    }
}
