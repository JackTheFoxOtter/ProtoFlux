using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestAsyncDefaultValueNode : AsyncActionNode<ExecutionContext>
    {
        public const int DEFAULT_VALUE = 42;
        public const int MULTIPLIER = 3;

        [DefaultValue(DEFAULT_VALUE)]
        public ValueInput<int> Value;

        public readonly ValueOutput<int> OutputValue;

        public AsyncCall Call;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            var _value = Value.Evaluate(context);

            OutputValue.Write(_value * MULTIPLIER, context);

            await Call.ExecuteAsync(context);

            return null;
        }
    }
}
