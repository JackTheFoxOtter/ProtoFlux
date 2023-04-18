using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text;
using NuGet.Frameworks;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class StoreTests
    {
        [TestMethod]
        public void ValueStoreAndCapture()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var dummyLocal0 = runtime.AddNode<LocalValue<int>>();
            var dummyStore0 = runtime.AddNode<StoredValue<int>>();

            var store = runtime.AddNode<StoredValue<int>>();
            var local = runtime.AddNode<LocalValue<int>>();
            var storeWrite = runtime.AddNode<DirectValueWrite<int>>();
            var localWrite = runtime.AddNode<DirectValueWrite<int>>();
            var addStore = runtime.AddNode<TestAddNodeInt>();
            var addLocal = runtime.AddNode<TestAddNodeInt>();
            var one = runtime.AddNode<ValueConstant<int>>();

            var dummyLocal1 = runtime.AddNode<LocalValue<int>>();
            var dummyStore1 = runtime.AddNode<StoredValue<int>>();
            var dummyLocal2 = runtime.AddNode<LocalValue<int>>();
            var dummyStore2 = runtime.AddNode<StoredValue<int>>();

            runtime.AddImpulseImport(storeWrite);

            one.Value = 1;

            storeWrite.Variable.Target = store;
            localWrite.Variable.Target = local;

            addStore.A.Source = one;
            addStore.B.Source = store;
            storeWrite.Value.Source = addStore;

            addLocal.A.Source = one;
            addLocal.B.Source = local;
            localWrite.Value.Source = addLocal;

            storeWrite.OnWritten.Target = localWrite;

            runtime.AddExport(store);
            runtime.AddExport(local);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Iteration 1");
            Assert.AreEqual(1, context.Values.Pop<int>(), "Store - Iteration 1");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Iteration 2");
            Assert.AreEqual(2, context.Values.Pop<int>(), "Store - Iteration 2");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Iteration 3");
            Assert.AreEqual(3, context.Values.Pop<int>(), "Store - Iteration 3");

            var values = new byte[context.SharedScope.ValuesStore.Length];
            var objects = new object[context.SharedScope.ObjectsStore.Length];

            var captured = context.SharedScope.CaptureScopeAndSwap(ref values, ref objects);

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Iteration Reset");
            Assert.AreEqual(1, context.Values.Pop<int>(), "Store - Iteration Reset");

            // Re-order the nodes
            for (int i = 0; i < runtime.NodeCount; i++)
                runtime.GetNode(i).IndexInGroup = runtime.NodeCount - i - 1;

            var dummyLocal3 = runtime.AddNode<LocalValue<int>>();
            var dummyStore3 = runtime.AddNode<StoredValue<int>>();

            runtime.SortNodesByIndex();
            runtime.Rebuild();

            runtime.RestoreSharedScope(captured, context, values, objects);

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Restored Scope - Iteration 4");
            Assert.AreEqual(4, context.Values.Pop<int>(), "Store - Restored Scope - Iteration 4");
        }

        [TestMethod]
        public void ObjectStoreAndCapture()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var dummyLocal0 = runtime.AddNode<LocalObject<string>>();
            var dummyStore0 = runtime.AddNode<StoredObject<string>>();

            var store = runtime.AddNode<StoredObject<string>>();
            var local = runtime.AddNode<LocalObject<string>>();
            var storeWrite = runtime.AddNode<DirectObjectWrite<string>>();
            var localWrite = runtime.AddNode<DirectObjectWrite<string>>();
            var input = runtime.AddObjectConstant<string>("Test");

            var dummyLocal1 = runtime.AddNode<LocalObject<string>>();
            var dummyStore1 = runtime.AddNode<StoredObject<string>>();
            var dummyLocal2 = runtime.AddNode<LocalObject<string>>();
            var dummyStore2 = runtime.AddNode<StoredObject<string>>();

            var concatStore = runtime.AddNode<TestStringConcatNode>();
            var concatLocal = runtime.AddNode<TestStringConcatNode>();

            runtime.AddImpulseImport(storeWrite);

            storeWrite.Variable.Target = store;
            localWrite.Variable.Target = local;

            concatStore.A.Source = input;
            concatStore.B.Source = store;
            storeWrite.Value.Source = concatStore;

            concatLocal.A.Source = input;
            concatLocal.B.Source = local;
            localWrite.Value.Source = concatLocal;

            storeWrite.OnWritten.Target = localWrite;

            runtime.AddExport(store);
            runtime.AddExport(local);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Local - Iteration 1");
            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Store - Iteration 1");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Local - Iteration 2");
            Assert.AreEqual("TestTest", context.Objects.Pop<string>(), "Store - Iteration 2");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Local - Iteration 3");
            Assert.AreEqual("TestTestTest", context.Objects.Pop<string>(), "Store - Iteration 3");

            var values = new byte[context.SharedScope.ValuesStore.Length];
            var objects = new object[context.SharedScope.ObjectsStore.Length];

            var captured = context.SharedScope.CaptureScopeAndSwap(ref values, ref objects);

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Local - Iteration Reset");
            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Store - Iteration Reset");

            // Re-order the nodes
            for (int i = 0; i < runtime.NodeCount; i++)
                runtime.GetNode(i).IndexInGroup = runtime.NodeCount - i - 1;

            var dummyLocal3 = runtime.AddNode<LocalObject<string>>();
            var dummyStore3 = runtime.AddNode<StoredObject<string>>();

            runtime.SortNodesByIndex();
            runtime.Rebuild();

            runtime.RestoreSharedScope(captured, context, values, objects);

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", context.Objects.Pop<string>(), "Local - Restored Scope - Iteration 4");
            Assert.AreEqual("TestTestTestTest", context.Objects.Pop<string>(), "Store - Restored Scope - Iteration 4");
        }

        [TestMethod]
        public void InheritedStore()
        {
            const float TEST_A = 42.00f;
            const float TEST_B = 0.42f;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ValueConstant<float>>();
            var store = runtime.AddNode<TestDerivedStore>();
            var relay = runtime.AddNode<ValueRelay<float>>();

            const0.Value = TEST_A;
            store.Input.Source = const0;
            relay.Input.Source = store;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            runtime.DoOnEachNode<TestDerivedStore>((n, c) => n.SetLocal(TEST_B, c), context);

            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(TEST_A + TEST_B, context.Values.Pop<float>());
        }
    }
}
