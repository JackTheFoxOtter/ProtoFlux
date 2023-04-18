using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestUpdateNode : VoidNode<ExtendedExecutionContext>, IScopeEventListener<ExtendedExecutionContext>, IExecutionUpdateReceiver<ExtendedExecutionContext>
    {
        public event Action<ExtendedExecutionContext> OnUpdate;

        public Call Pulse;

        public void AddedToScope(ExtendedExecutionContext context)
        {
            var path = context.CaptureContextPath();

            context.Updates.RegisterNode(path, this, 0);
        }

        public void RemovedFromScope(ExtendedExecutionContext context)
        {
            var path = context.CaptureContextPath();

            context.Updates.UnregisterNode(path, this, 0);
        }

        public void Update(ExtendedExecutionContext context)
        {
            OnUpdate?.Invoke(context);

            Pulse.Execute(context);
        }
    }
}
