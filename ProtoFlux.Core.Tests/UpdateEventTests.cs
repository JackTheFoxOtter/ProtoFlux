using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class UpdateEventTests
    {
        [TestMethod]
        public void SimpleUpdate()
        {
            bool updated = false;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExtendedExecutionContext>>();

            var node = runtime.AddNode<TestUpdateNode>();

            node.OnUpdate += c => updated = true;

            runtime.Rebuild();

            var context = new ExtendedExecutionContext();

            var scopeEvents = new ScopeAddRemoveDispatcher<ExtendedExecutionContext>();
            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            context.Updates.UpdateAllBuckets(runtime, context);

            Assert.IsTrue(updated);
        }

        [TestMethod]
        public void RebuiltUpdate()
        {
            bool updated = false;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExtendedExecutionContext>>();

            var node = runtime.AddNode<TestUpdateNode>();

            node.OnUpdate += c => updated = true;

            runtime.Rebuild();

            var context = new ExtendedExecutionContext();

            var scopeEvents = new ScopeAddRemoveDispatcher<ExtendedExecutionContext>();
            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            context.Updates.UpdateAllBuckets(runtime, context);

            Assert.IsTrue(updated, "First update");

            updated = false;

            // reorder the nodes
            var dummy = runtime.AddNode<ContinuationRelay>();
            dummy.IndexInGroup = 0;
            node.IndexInGroup = 1;

            runtime.SortNodesByIndex();
            runtime.Rebuild();

            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            context.Updates.UpdateAllBuckets(runtime, context);

            Assert.IsTrue(updated, "Update after rebuild");
        }
    }
}
