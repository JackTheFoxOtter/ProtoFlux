using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    [NodeOverload("Test.TestMix")]
    public class TestOverloadInt : ValueFunctionNode<ExecutionContext, int>
    {
        public ValueArgument<int> OnTrue;
        public ValueArgument<int> OnFalse;
        public ValueArgument<bool> Condition;

        protected override int Compute(ExecutionContext context)
        {
            return Condition.ReadValue(context) ? OnTrue.ReadValue(context) : OnFalse.ReadValue(context);
        }
    }

    [NodeOverload("Test.TestMix")]
    public class TestOverloadIntFloat : ValueFunctionNode<ExecutionContext, float>
    {
        public ValueArgument<int> OnTrue;
        public ValueArgument<float> OnFalse;
        public ValueArgument<bool> Condition;

        protected override float Compute(ExecutionContext context)
        {
            return Condition.ReadValue(context) ? OnTrue.ReadValue(context) : OnFalse.ReadValue(context);
        }
    }

    [NodeOverload("Test.TestMix")]
    public class TestOverloadFloatInt : ValueFunctionNode<ExecutionContext, float>
    {
        public ValueArgument<float> OnTrue;
        public ValueArgument<int> OnFalse;
        public ValueArgument<bool> Condition;

        protected override float Compute(ExecutionContext context)
        {
            return Condition.ReadValue(context) ? OnTrue.ReadValue(context) : OnFalse.ReadValue(context);
        }
    }

    [NodeOverload("Test.TestMix")]
    public class TestOverloadGeneric<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public ValueArgument<T> OnTrue;
        public ValueArgument<T> OnFalse;
        public ValueArgument<bool> Condition;

        protected override T Compute(ExecutionContext context)
        {
            return Condition.ReadValue(context) ? OnTrue.ReadValue(context) : OnFalse.ReadValue(context);
        }
    }
}
