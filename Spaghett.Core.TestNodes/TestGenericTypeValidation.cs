using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    [NodeOverload("Test.Validation")]
    public class TestGenericTypeValidation<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public static bool IsValidGenericType => typeof(T) != typeof(bool);

        public ValueArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadValue(context);
    }
}
