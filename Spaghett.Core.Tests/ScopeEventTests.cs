using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class ScopeEventTests
    {
        [TestMethod]
        public void SimpleScopeEvent()
        {
            bool added = false;
            bool removed = false;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var eventNode = runtime.AddNode<TestScopeEventNode>();

            eventNode.OnAdded += c => added = true;
            eventNode.OnRemoved += c => removed = true;

            var scopeEvents = new ScopeAddRemoveDispatcher<ExecutionContext>();
            var context = new ExecutionContext();

            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            Assert.IsTrue(added, "Node has been added");
            Assert.IsFalse(removed, "Node has not been removed yet");

            added = false;
            removed = false;

            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            Assert.IsFalse(added, "Nothing has changed");
            Assert.IsFalse(removed, "Nothing has changed");

            added = false;
            removed = false;

            runtime.RemoveNode(eventNode);

            scopeEvents.UpdateScopesAndSendRemoved(runtime, context);
            scopeEvents.SendAddedEvents(runtime, context);

            Assert.IsFalse(added, "Node was not added");
            Assert.IsTrue(removed, "Node was removed");
        }

        [TestMethod]
        public void NestedScopeEvent()
        {
            bool added0 = false;
            bool removed0 = false;
            bool added1 = false;
            bool removed1 = false;

            void Reset()
            {
                added0 = false;
                added1 = false;
                removed0 = false;
                removed1 = false;
            }

            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var eventNode = nestedRuntime.AddNode<TestScopeEventNode>();

            var emptyGroup = new NodeGroup("Empty");
            var emptyRuntime = emptyGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();
            emptyRuntime.Rebuild();

            var nested0 = rootRuntime.AddNestedNode(nestedRuntime);
            var nested1 = rootRuntime.AddNestedNode(nestedRuntime);

            eventNode.OnAdded += c =>
            {
                if (c.CurrentNestedNode == nested0)
                    added0 = true;

                if (c.CurrentNestedNode == nested1)
                    added1 = true;
            };

            eventNode.OnRemoved += c =>
            {
                if (c.CurrentNestedNode == nested0)
                    removed0 = true;

                if (c.CurrentNestedNode == nested1)
                    removed1 = true;
            };

            var scopeEvents = new ScopeAddRemoveDispatcher<ExecutionContext>();
            var context = new ExecutionContext();

            scopeEvents.UpdateScopesAndSendRemoved(rootRuntime, context);
            scopeEvents.SendAddedEvents(rootRuntime, context);

            Assert.IsTrue(added0, "Nested0 was added");
            Assert.IsTrue(added1, "Nested1 was added");
            Assert.IsFalse(removed0, "Nothing was removed");
            Assert.IsFalse(removed1, "Nothing was removed");

            Reset();

            scopeEvents.UpdateScopesAndSendRemoved(rootRuntime, context);
            scopeEvents.SendAddedEvents(rootRuntime, context);

            Assert.IsFalse(added0, "Nothing was changed");
            Assert.IsFalse(added1, "Nothing was changed");
            Assert.IsFalse(removed0, "Nothing was changed");
            Assert.IsFalse(removed1, "Nothing was changed");

            Reset();

            // Point one of the nested nodes to the empty runtime, so the other node will be effectively removed
            nested1.Target = emptyRuntime;

            scopeEvents.UpdateScopesAndSendRemoved(rootRuntime, context);
            scopeEvents.SendAddedEvents(rootRuntime, context);

            Assert.IsFalse(added0, "Nested0 wasn't affected");
            Assert.IsFalse(removed0, "Nested0 wasn't affected");
            Assert.IsFalse(added1, "Nested1 wasn't added");
            Assert.IsTrue(removed1, "Nested1 was removed");

            Reset();

            nested1.Target = nestedRuntime;

            scopeEvents.UpdateScopesAndSendRemoved(rootRuntime, context);
            scopeEvents.SendAddedEvents(rootRuntime, context);

            Assert.IsFalse(added0, "Nested0 wasn't affected");
            Assert.IsFalse(removed0, "Nested0 wasn't affected");
            Assert.IsTrue(added1, "Nested1 was added again");
            Assert.IsFalse(removed1, "Nested1 wasn't removed");

            Reset();

            // remove the node directly from the nested, which will cause both to be removed
            nestedRuntime.RemoveNode(eventNode);
            nestedRuntime.Rebuild();

            scopeEvents.UpdateScopesAndSendRemoved(rootRuntime, context);
            scopeEvents.SendAddedEvents(rootRuntime, context);

            Assert.IsFalse(added0, "Nested0 wasn't added");
            Assert.IsTrue(removed0, "Both instances were removed");
            Assert.IsFalse(added1, "Nested1 wasn't added");
            Assert.IsTrue(removed1, "Both instances were removed");
        }
    }
}
