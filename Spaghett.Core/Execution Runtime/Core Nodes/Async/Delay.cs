using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class DelayTimeSpan : AsyncActionFlowNode<ExecutionContext>
    {
        public ValueInput<TimeSpan> Duration;

        protected override Task Do(ExecutionContext context)
        {
            var duration = Duration.Evaluate(context);

            return Task.Delay(duration);
        }
    }
}
