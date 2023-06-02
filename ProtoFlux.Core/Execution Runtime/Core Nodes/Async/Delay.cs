using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeName("Flow Delay")]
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

    [NodeName("Flow Delay")]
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

    [NodeName("Flow Delay")]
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

    [NodeName("Flow Delay")]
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

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithData")]
    public class DelayWithValueTimeSpan<T> : AsyncActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public AsyncCall OnTriggered;

        public ValueInput<TimeSpan> Duration;

        public ValueInput<T> Value;
        public readonly ValueOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(duration);

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithValueSecondsDouble<T> : AsyncActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public AsyncCall OnTriggered;

        public ValueInput<double> Duration;

        public ValueInput<T> Value;
        public readonly ValueOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithValueSecondsFloat<T> : AsyncActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public AsyncCall OnTriggered;

        public ValueInput<float> Duration;

        public ValueInput<T> Value;
        public readonly ValueOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithValueSecondsInt<T> : AsyncActionFlowNode<ExecutionContext>
        where T : unmanaged
    {
        public AsyncCall OnTriggered;

        public ValueInput<int> Duration;

        public ValueInput<T> Value;
        public readonly ValueOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithData")]
    public class DelayWithObjectTimeSpan<T> : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<TimeSpan> Duration;

        public ObjectInput<T> Value;
        public readonly ObjectOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(duration);

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithObjectSecondsDouble<T> : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<double> Duration;

        public ObjectInput<T> Value;
        public readonly ObjectOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithObjectSecondsFloat<T> : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<float> Duration;

        public ObjectInput<T> Value;
        public readonly ObjectOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }

    [NodeName("Flow Delay")]
    [NodeOverload("Core.DelayWithDataSeconds")]
    public class DelayWithObjectSecondsInt<T> : AsyncActionFlowNode<ExecutionContext>
    {
        public AsyncCall OnTriggered;

        public ValueInput<int> Duration;

        public ObjectInput<T> Value;
        public readonly ObjectOutput<T> DelayedValue;

        protected override async Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);
            DelayedValue.Write(Value.Evaluate(context), context);

            var delayTask = Task.Delay(TimeSpan.FromSeconds(duration));

            await OnTriggered.ExecuteAsync((context));

            await delayTask;
        }
    }
}
