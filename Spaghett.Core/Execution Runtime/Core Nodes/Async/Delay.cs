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
        public AsyncCall OnTriggered;

        public ValueInput<TimeSpan> Duration;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            var delayTask = Task.Delay(duration);

            await OnTriggered.ExecuteAsync(context);

            await delayTask;
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsDouble : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<double> Duration;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync(context);

            await delayTask;
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsFloat : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<float> Duration;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync(context);

            await delayTask;
        }
    }

    [NodeOverload("Core.DelaySeconds")]
    public class DelaySecondsInt : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<int> Duration;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync(context);

            await delayTask;
        }
    }
}
