using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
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
        public void GenericGlobal()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<IList<int>>("Test");
            var node = runtime.AddNode<TestGlobalGenericNode<int>>();
            node.Source.Global = global;

            runtime.AddExport(node);

            runtime.Rebuild();

            var context = new ExecutionContext();
            var value = new SimpleGlobalValue<IList<int>>();
            var globals = new IGlobalValue[1];
            globals[0] = value;

            runtime.MapGlobals(globals, context);

            runtime.UpdateGlobal(global, null, context);

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(0, context.Values.Pop<int>());

            var list = new List<int>();
            list.Add(42);

            value.SetValue(list);

            runtime.UpdateGlobal(global, list, context);

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(42, context.Values.Pop<int>());
        }

        [TestMethod]
        public void SimpleGlobalUpdate()
        {
            string newValue = "NEW";

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<string>("Test");

            var node = runtime.AddNode<TestGlobalUpdateNode<string>>();

            node.Global.Global = global;

            node.OnChanged = (@new, context) => newValue = @new;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.UpdateGlobal(global, "Test", context);

            Assert.AreEqual("Test", newValue, "New value should be \"Test\"");
        }

        [TestMethod]
        public void SimpleGlobalUpdateWithGenerics()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<List<int>>("Test");

            var node = runtime.AddNode<TestGlobalDerived<int>>();

            node.Data.Global = global;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.UpdateGlobal(global, new List<int>(), context);
        }

        [TestMethod]
        public void SimpleGlobalListUpdate()
        {
            string newValue = "NEW";

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var global = runtime.AddGlobal<string>("Test");

            var node = runtime.AddNode<TestGlobalListUpdateNode>();
            node.Globals.AddGlobalRef(global);

            node.OnChanged = (index, value, context) => newValue = value as string;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.UpdateGlobal(global, "TestList", context);

            Assert.AreEqual("TestList", newValue, "New value should be \"TestList\"");
        }

        [TestMethod]
        public void NestedGlobalUpdate()
        {
            string newValue = "NEW";

            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal = rootRuntime.AddGlobal<string>("RootTest");

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal = nestedRuntime.AddGlobal<string>("NestedTest");

            var updateNode = nestedRuntime.AddNode<TestGlobalUpdateNode<string>>();

            updateNode.Global.Global = nestedGlobal;

            updateNode.OnChanged = (value, context) => newValue = value;

            var nested = rootRuntime.AddNestedNode(nestedRuntime);
            nested.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal;

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            rootRuntime.UpdateGlobal(rootGlobal, "TestNested", context);

            Assert.AreEqual("TestNested", newValue, "New value should be \"TestNested\"");
        }

        [TestMethod]
        public void InfiniteRecursion()
        {
            string rootNewValue = "NEW";
            string nestedNewValue0 = "NEW";
            string nestedNewValue1 = "NEW";

            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal = rootRuntime.AddGlobal<string>("RootTest");

            var rootUpdateNode = rootRuntime.AddNode<TestGlobalUpdateNode<string>>();

            rootUpdateNode.Global.Global = rootGlobal;

            rootUpdateNode.OnChanged = (value, context) => rootNewValue = value;

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal = nestedRuntime.AddGlobal<string>("NestedTest");

            var nestedUpdateNode = nestedRuntime.AddNode<TestGlobalUpdateNode<string>>();

            nestedUpdateNode.Global.Global = nestedGlobal;

            int enterCount = 0;

            nestedUpdateNode.OnChanged = (value, context) =>
            {
                if (enterCount == 0)
                    nestedNewValue0 = value;
                else if (enterCount == 1)
                    nestedNewValue1 = value;
                else
                    throw new InvalidOperationException("Change triggered too many times!");

                enterCount++;
            };

            var nested0 = rootRuntime.AddNestedNode(nestedRuntime);
            nested0.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal;

            var nested1 = rootRuntime.AddNestedNode(nestedRuntime);
            nested1.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal;

            var superNested = nestedRuntime.AddNestedNode(rootRuntime);
            superNested.GlobalRefs.GetGlobalRef<string>(0).Global = nestedGlobal;

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            rootRuntime.UpdateGlobal(rootGlobal, "TestInfinite", context);

            Assert.AreEqual("TestInfinite", rootNewValue, "New root value should be \"TestInfinite\"");
            Assert.AreEqual("TestInfinite", nestedNewValue0, "New nested value 0 should also be \"TestInfinite\"");
            Assert.AreEqual("TestInfinite", nestedNewValue1, "New nested value 1 should also be \"TestInfinite\"");
        }

        [TestMethod]
        public void SimpleGlobalAccess()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var global = runtime.AddGlobal<string>("Test");

            var globalToEval = runtime.AddNode<GlobalToObjectOutput<string>>();
            globalToEval.Global.Global = global;

            runtime.AddExport(globalToEval);

            var value = new SimpleGlobalValue<string>();
            value.SetValue("GlobalTest");

            var globals = new IGlobalValue[1];
            globals[0] = value;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(null, context.Objects.Pop<string>(), "Globals haven't been mapped yet, value should be null.");

            runtime.MapGlobals(globals, context);

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("GlobalTest",  context.Objects.Pop<string>(), "Value provided by the global");
        }

        [TestMethod]
        public void NestedGlobalAccess()
        {
            var rootGroup = new NodeGroup("Root");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootGlobal0 = rootRuntime.AddGlobal<string>("RootTest0");
            var rootGlobal1 = rootRuntime.AddGlobal<string>("RootTest1");

            var nestedGroup = new NodeGroup("Group");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedGlobal = nestedRuntime.AddGlobal<string>("Test");

            var globalToEval = nestedRuntime.AddNode<GlobalToObjectOutput<string>>();
            globalToEval.Global.Global = nestedGlobal;

            nestedRuntime.AddExport(globalToEval);

            var value0 = new SimpleGlobalValue<string>();
            value0.SetValue("GlobalTest0");

            var value1 = new SimpleGlobalValue<string>();
            value1.SetValue("GlobalTest1");

            var globals = new IGlobalValue[2];
            globals[0] = value0;
            globals[1] = value1;

            var nested0 = rootRuntime.AddNestedNode(nestedRuntime);
            nested0.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal0;

            var nested1 = rootRuntime.AddNestedNode(nestedRuntime);
            nested1.GlobalRefs.GetGlobalRef<string>(0).Global = rootGlobal1;

            rootRuntime.AddExport(nested1.Outputs.GetObjectOutput<string>(0));
            rootRuntime.AddExport(nested0.Outputs.GetObjectOutput<string>(0));

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            rootRuntime.BeginStackFrame(context);
            rootRuntime.RunEvaluation(context);
            rootRuntime.EndStackFrame(context);

            Assert.AreEqual(null, context.Objects.Pop<string>(), "Globals haven't been mapped yet, value should be null.");
            Assert.AreEqual(null, context.Objects.Pop<string>(), "Globals haven't been mapped yet, value should be null.");

            rootRuntime.MapGlobals(globals, context);

            rootRuntime.UpdateGlobalsToInitialValue(context);

            rootRuntime.BeginStackFrame(context);
            rootRuntime.RunEvaluation(context);
            rootRuntime.EndStackFrame(context);

            Assert.AreEqual("GlobalTest0", context.Objects.Pop<string>(), "Value provided by the global 0");
            Assert.AreEqual("GlobalTest1", context.Objects.Pop<string>(), "Value provided by the global 1");

            rootRuntime.ResetGlobalsToDefault(context);
        }
    }
}
