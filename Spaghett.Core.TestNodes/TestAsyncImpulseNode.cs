using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.TestNodes
{
    public class TestAsyncImpulseNode : AsyncActionBreakableFlowNode<ExecutionContext>
    {
        public System.Func<Task> OnTriggered;
        public bool Continue = true;

        protected override async Task<bool> Do(ExecutionContext context)
        {
            if (OnTriggered != null)
                await OnTriggered().ConfigureAwait(false);

            return Continue;
        }
    }
}
