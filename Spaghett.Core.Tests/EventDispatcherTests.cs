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

        //[TestMethod]
        //public void NestedEventDispatch()
        //{
        //    var root = new NodeGroup("Root");
        //    var rootRuntime = root.AddRuntime<ExecutionRuntime<ExecutionContext>>();

        //    var nested = new NodeGroup("Nested");
        //    var nestedRuntime = nested.AddRuntime<ExecutionRuntime<ExecutionContext>>();

        //    var superNested = new NodeGroup("SuperNested");
        //    var superNestedRuntime = superNested.AddRuntime<ExecutionRuntime<ExecutionContext>>();

        //}
    }
}
