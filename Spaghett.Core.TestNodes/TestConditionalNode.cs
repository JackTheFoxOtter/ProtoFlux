using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestConditionalNode : ValueFunctionNode<ExecutionContext, float>
    {
        public ValueInput<float> True;
        public ValueInput<float> False;

        public ValueArgument<bool> Condition;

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
