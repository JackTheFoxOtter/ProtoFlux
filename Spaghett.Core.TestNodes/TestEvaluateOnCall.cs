using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestEvaluateValueOnCall<T> : VoidNode<ExecutionContext>
        where T : unmanaged
    {
        [ConditionalInput]
        public ValueInput<T> Value;

        public T TestEvaluate(ExecutionContext context) => Value.Evaluate(context);
    }
}
