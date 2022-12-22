using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    [NodeOverload("Testing.Add")]
    public class TestAddNodeInt : ValueFunctionNode<ExecutionContext, int>
    {
        public const int DEFAULT_A_VALUE = 7;

        [DefaultValue(DEFAULT_A_VALUE)]
        public ValueInput<int> A;
        public ValueInput<int> B;

        protected override int Compute(ExecutionContext context)
        {
            var _a = A.ReadValue(context);
            var _b = B.ReadValue(context);

            return _a + _b;
        }
    }

    [NodeOverload("Testing.Add")]
    public class TestAddNodeFloat : ValueFunctionNode<ExecutionContext, float>
    {
        public const float DEFAULT_A_VALUE = 7.7f;

        [DefaultValue(DEFAULT_A_VALUE)]
        public ValueInput<float> A;
        public ValueInput<float> B;

        protected override float Compute(ExecutionContext context)
        {
            var _a = A.ReadValue(context);
            var _b = B.ReadValue(context);

            return _a + _b;
        }
    }
}
