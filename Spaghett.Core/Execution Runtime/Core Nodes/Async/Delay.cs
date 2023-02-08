using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Delay")]
    public class DelayTimeSpan : AsyncActionFlowNode<ExecutionContext>
    {
        public ValueInput<TimeSpan> Duration;

        protected override Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            return Task.Delay(duration);
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsDouble : AsyncActionFlowNode<ExecutionContext>
    {
        public ValueInput<double> Duration;

        protected override Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            return Task.Delay(TimeSpan.FromSeconds(duration));
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsFloat : AsyncActionFlowNode<ExecutionContext>
    {
        public ValueInput<float> Duration;

        protected override Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            return Task.Delay(TimeSpan.FromSeconds(duration));
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsInt : AsyncActionFlowNode<ExecutionContext>
    {
        public ValueInput<int> Duration;

        protected override Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            return Task.Delay(TimeSpan.FromSeconds(duration));
        }
    }
}
