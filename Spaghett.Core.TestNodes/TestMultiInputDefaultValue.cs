using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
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
}
