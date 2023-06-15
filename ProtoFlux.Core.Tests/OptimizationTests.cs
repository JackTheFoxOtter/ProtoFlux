using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using NuGet.Frameworks;
using System.IO.Pipes;
using ProtoFlux.Runtimes.Execution.Nodes.Casts;
using System.Collections;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class OptimizationTests
    {
        [TestMethod]
        public void RelayOptimization()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            ContinuationRelay lastRelay = null;

            for(int i = 0; i < 10000; i++)
            {
                var relay = runtime.AddNode<ContinuationRelay>();

                if (lastRelay == null)
                    runtime.AddImpulseImport(relay);
                else
                    lastRelay.Next.Target = relay;

                lastRelay = relay;
            }

            var testImpulse = runtime.AddNode<TestImpulseNode>();

            lastRelay.Next.Target = testImpulse;

            bool triggered = false;

            testImpulse.OnTriggered += () => triggered = true;

            runtime.Rebuild();

            Assert.AreEqual(1, runtime.GetSyncOperationSequenceSteps((ISyncOperation)runtime.GetImpulseImport(0)));

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.EndStackFrame(context);

            Assert.IsTrue(triggered);
        }
    }
}
