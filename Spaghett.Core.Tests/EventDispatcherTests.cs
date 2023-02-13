using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;
using System.Text;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class EventDispatcherTests
    {
        [TestMethod]
        public void SimpleEventDispatch()
        {
            string evaluated = null;

            var dispatcher = new ExecutionEventDispatcher<ExecutionContext>();

            var group = new NodeGroup("Root");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var global = runtime.AddGlobal<ITestEventSource<string>>("EventSource");

            var eventNode = runtime.AddNode<TestEventDispatchNode<string>>();
            var evalOnImpulse = runtime.AddNode<TestEvaluateObjectOnImpulseNode<string>>();

            evalOnImpulse.OnTriggered += v => evaluated = v;

            eventNode.Dispatcher = dispatcher;
            eventNode.EventSource.Global = global;

            eventNode.OnEvent.Target = evalOnImpulse;
            evalOnImpulse.Value.Source = eventNode.EventArg;

            runtime.Rebuild();

            var context = new ExecutionContext();
            var eventSource0 = new TestEventSource<string>();
            var eventSource1 = new TestEventSource<string>();

            runtime.UpdateGlobal(global, eventSource0, context);

            eventSource0.TriggerEvent("TestEvent0");

            dispatcher.DispatchEvents(runtime, context);

            Assert.AreEqual("TestEvent0", evaluated);

            runtime.UpdateGlobal(global, eventSource1, context);

            eventSource1.TriggerEvent("TestEvent1");
            eventSource0.TriggerEvent("TestEvent0");

            Assert.AreEqual(1, dispatcher.ScheduledEventCount, "Only one event should be scheduled - the first event source should be unregistered");

            dispatcher.DispatchEvents(runtime, context);

            Assert.AreEqual("TestEvent1", evaluated, "Should have the result from the second event dispatcher");
        }

        [TestMethod]
        public void NestedEventDispatch()
        {
            List<string> events = new List<string>();

            var dispatcher = new ExecutionEventDispatcher<ExecutionContext>();

            var root = new NodeGroup("Root");
            var rootRuntime = root.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal0 = rootRuntime.AddGlobal<ITestEventSource<string>>("EventSource - Root");
            var rootGlobal1 = rootRuntime.AddGlobal<ITestEventSource<string>>("EventSource - Nested");
            var rootGlobal2 = rootRuntime.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested0");
            var rootGlobal3 = rootRuntime.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested1");

            var nested = new NodeGroup("Nested");
            var nestedRuntime = nested.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal0 = nestedRuntime.AddGlobal<ITestEventSource<string>>("EventSource - Nested");
            var nestedGlobal1 = nestedRuntime.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested0");
            var nestedGlobal2 = nestedRuntime.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested1");

            var superNested0 = new NodeGroup("SuperNested0");
            var superNestedRuntime0 = superNested0.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var superNestedGlobal0 = superNestedRuntime0.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested0");

            var superNested1 = new NodeGroup("SuperNested1");
            var superNestedRuntime1 = superNested1.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var superNestedGlobal1 = superNestedRuntime1.AddGlobal<ITestEventSource<string>>("EventSource - SuperNested1");

            var rootEvent = rootRuntime.AddNode<TestEventDispatchNode<string>>();
            var nestedEvent = nestedRuntime.AddNode<TestEventDispatchNode<string>>();
            var superNestedEvent0 = superNestedRuntime0.AddNode<TestEventDispatchNode<string>>();
            var superNestedEvent1 = superNestedRuntime1.AddNode<TestEventDispatchNode<string>>();

            var rootEval = rootRuntime.AddNode<TestEvaluateObjectOnImpulseNode<string>>();
            var nestedEval = nestedRuntime.AddNode<TestEvaluateObjectOnImpulseNode<string>>();
            var superNestedEval0 = superNestedRuntime0.AddNode<TestEvaluateObjectOnImpulseNode<string>>();
            var superNestedEval1 = superNestedRuntime1.AddNode<TestEvaluateObjectOnImpulseNode<string>>();

            rootEvent.EventSource.Global = rootGlobal0;
            nestedEvent.EventSource.Global = nestedGlobal0;
            superNestedEvent0.EventSource.Global = superNestedGlobal0;
            superNestedEvent1.EventSource.Global = superNestedGlobal1;

            rootEval.Value.Source = rootEvent.EventArg;
            nestedEval.Value.Source = nestedEvent.EventArg;
            superNestedEval0.Value.Source = superNestedEvent0.EventArg;
            superNestedEval1.Value.Source = superNestedEvent1.EventArg;

            rootEvent.OnEvent.Target = rootEval;
            nestedEvent.OnEvent.Target = nestedEval;
            superNestedEvent0.OnEvent.Target = superNestedEval0;
            superNestedEvent1.OnEvent.Target = superNestedEval1;

            rootEval.OnTriggered += v => events.Add("Root - " + v);
            nestedEval.OnTriggered += v => events.Add("Nested - " + v);
            superNestedEval0.OnTriggered += v => events.Add("SuperNested0 - " + v);
            superNestedEval1.OnTriggered += v => events.Add("SuperNested1 - " + v);

            rootEvent.Dispatcher = dispatcher;
            nestedEvent.Dispatcher = dispatcher;
            superNestedEvent0.Dispatcher = dispatcher;
            superNestedEvent1.Dispatcher = dispatcher;

            var nestedNode = rootRuntime.AddNestedNode(nestedRuntime);
            var superNestedNode0 = nestedRuntime.AddNestedNode(superNestedRuntime0);
            var superNestedNode1 = nestedRuntime.AddNestedNode(superNestedRuntime1);

            nestedNode.GlobalRefs.SetGlobalRefBinding(0, rootGlobal1);
            nestedNode.GlobalRefs.SetGlobalRefBinding(1, rootGlobal2);
            nestedNode.GlobalRefs.SetGlobalRefBinding(2, rootGlobal3);

            superNestedNode0.GlobalRefs.SetGlobalRefBinding(0, nestedGlobal1);
            superNestedNode1.GlobalRefs.SetGlobalRefBinding(0, nestedGlobal2);

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();
            superNestedRuntime0.Rebuild();
            superNestedRuntime1.Rebuild();

            var context = new ExecutionContext();

            var eventSourceRoot = new TestEventSource<string>();
            var eventSourceNested = new TestEventSource<string>();
            var eventSourceSuperNested0 = new TestEventSource<string>();
            var eventSourceSuperNested1 = new TestEventSource<string>();

            rootRuntime.UpdateGlobal(rootGlobal0, eventSourceRoot, context);
            rootRuntime.UpdateGlobal(rootGlobal1, eventSourceNested, context);
            rootRuntime.UpdateGlobal(rootGlobal2, eventSourceSuperNested0, context);
            rootRuntime.UpdateGlobal(rootGlobal3, eventSourceSuperNested1, context);

            eventSourceNested.TriggerEvent("0");
            eventSourceRoot.TriggerEvent("1");
            eventSourceSuperNested0.TriggerEvent("2");
            eventSourceSuperNested0.TriggerEvent("3");
            eventSourceNested.TriggerEvent("4");
            eventSourceSuperNested0.TriggerEvent("5");
            eventSourceSuperNested1.TriggerEvent("6");
            eventSourceRoot.TriggerEvent("7");
            eventSourceNested.TriggerEvent("8");
            eventSourceSuperNested1.TriggerEvent("9");

            Assert.AreEqual(10, dispatcher.ScheduledEventCount, "Triggered 10 events, should be 10 scheduled");

            dispatcher.DispatchEvents(rootRuntime, context);

            Assert.AreEqual(10, events.Count, "Dispatched 10 events, should have 10 evaluation results");

            Assert.AreEqual("Nested - 0", events[0]);
            Assert.AreEqual("Root - 1", events[1]);
            Assert.AreEqual("SuperNested0 - 2", events[2]);
            Assert.AreEqual("SuperNested0 - 3", events[3]);
            Assert.AreEqual("Nested - 4", events[4]);
            Assert.AreEqual("SuperNested0 - 5", events[5]);
            Assert.AreEqual("SuperNested1 - 6", events[6]);
            Assert.AreEqual("Root - 7", events[7]);
            Assert.AreEqual("Nested - 8", events[8]);
            Assert.AreEqual("SuperNested1 - 9", events[9]);

            Assert.IsTrue(context.IsEmpty, "Context should be empty after all operations are done successfully");
        }
    }
}
