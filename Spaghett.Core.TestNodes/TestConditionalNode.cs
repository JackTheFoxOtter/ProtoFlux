using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestConditionalNode : ValueFunctionNode<ExecutionContext, float>
    {
        [ConditionalInput]
        public ValueInput<float> True;
        [ConditionalInput]
        public ValueInput<float> False;

        public ValueInput<bool> Condition;

        protected override float Compute(ExecutionContext context)
        {
            var _condition = Condition.ReadValue(context);

            if (_condition)
                return True.Evaluate(context);
            else
                return False.Evaluate(context);
        }
    }
}
