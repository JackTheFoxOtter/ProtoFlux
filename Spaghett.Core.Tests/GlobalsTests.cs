using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class GlobalsTests
    {
        [TestMethod]
        public void ListenerTracking()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<object>("Test");

            Assert.AreEqual(0, global.ListenerCount, "Initially global has no listeners");

            var node = runtime.AddNode<GlobalToObjectOutput<object>>();

            node.Global.Global = global;

            Assert.AreEqual(1, global.ListenerCount, "Global has a listener after being assigned on a node");

            node.Global.Global = null;

            Assert.AreEqual(0, global.ListenerCount, "Global has no longer a listener after binding being set to null");

            node.SetGlobalRefBinding(0, global);

            Assert.AreEqual(1, global.ListenerCount, "Global has a listener again after being set through reflection");

            runtime.RemoveNode(node);

            Assert.AreEqual(0, global.ListenerCount, "Global has no listeners after the listening node has been removed.");
        }

        [TestMethod]
        public void SimpleGlobalUpdate()
        {
            string oldValue = "OLD";
            string newValue = "NEW";

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<string>("Test");

            var node = runtime.AddNode<TestGlobalUpdateNode<string>>();

            node.Global.Global = global;

            node.OnChanged = (@old, @new, context) =>
            {
                oldValue = @old;
                newValue = @new;
            };

            runtime.Rebuild();

            var context = new ExecutionContext();

            global.ValueChanged(null, "Test", context);

            Assert.AreEqual(null, oldValue, "Old value is null");
            Assert.AreEqual("Test", newValue, "New value should be \"Test\"");
        }

        [TestMethod]
        public void SimpleGlobalListUpdate()
        {
            string oldValue = "OLD";
            string newValue = "NEW";

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<string>("Test");

            var node = runtime.AddNode<TestGlobalListUpdateNode>();
            node.Globals.AddGlobalRef(global);

            node.OnChanged = (index, @old, @new, context) =>
            {
                oldValue = @old as string;
                newValue = @new as string;
            };

            runtime.Rebuild();

            var context = new ExecutionContext();

            global.ValueChanged(null, "TestList", context);

            Assert.AreEqual(null, oldValue, "Old value is null");
            Assert.AreEqual("TestList", newValue, "New value should be \"TestList\"");
        }

        [TestMethod]
        public void NestedGlobalUpdate()
        {
            string oldValue = "OLD";
            string newValue = "NEW";

            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal = rootRuntime.AddGlobal<string>("RootTest");

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal = nestedRuntime.AddGlobal<string>("NestedTest");

            var updateNode = nestedRuntime.AddNode<TestGlobalUpdateNode<string>>();

            updateNode.Global.Global = nestedGlobal;

            updateNode.OnChanged = (@old, @new, context) =>
            {
                oldValue = @old;
                newValue = @new;
            };

            var nested = rootRuntime.AddNestedNode(nestedRuntime);
            nested.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal;

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            rootGlobal.ValueChanged(null, "TestNested", context);

            Assert.AreEqual(null, oldValue, "Old value is null");
            Assert.AreEqual("TestNested", newValue, "New value should be \"TestNested\"");
        }

        [TestMethod]
        public void InfiniteRecursion()
        {
            string rootOldValue = "OLD";
            string rootNewValue = "NEW";
            string nestedOldValue = "OLD";
            string nestedNewValue = "NEW";

            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal = rootRuntime.AddGlobal<string>("RootTest");

            var rootUpdateNode = rootRuntime.AddNode<TestGlobalUpdateNode<string>>();

            rootUpdateNode.Global.Global = rootGlobal;

            rootUpdateNode.OnChanged = (@old, @new, context) =>
            {
                rootOldValue = @old;
                rootNewValue = @new;
            };

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal = nestedRuntime.AddGlobal<string>("NestedTest");

            var nestedUpdateNode = nestedRuntime.AddNode<TestGlobalUpdateNode<string>>();

            nestedUpdateNode.Global.Global = nestedGlobal;

            nestedUpdateNode.OnChanged = (@old, @new, context) =>
            {
                nestedOldValue = @old;
                nestedNewValue = @new;
            };

            var nested = rootRuntime.AddNestedNode(nestedRuntime);
            nested.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal;

            var superNested = nestedRuntime.AddNestedNode(rootRuntime);
            superNested.GlobalRefs.GetGlobalRef<string>(0).Global = nestedGlobal;

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            context.TryEnterRuntimeOnce(rootRuntime);
            rootGlobal.ValueChanged(null, "TestInfinite", context);
            context.ExitRuntimeOnce(rootRuntime);

            Assert.AreEqual(null, rootOldValue, "Root Old value is null");
            Assert.AreEqual(null, nestedOldValue, "Nested Old value is also null");
            Assert.AreEqual("TestInfinite", rootNewValue, "New root value should be \"TestInfinite\"");
            Assert.AreEqual("TestInfinite", nestedNewValue, "New nested value should also be \"TestInfinite\"");
        }
    }
}
