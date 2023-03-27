using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;
using System.Text;
using NuGet.Frameworks;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class StoreTests
    {
        [TestMethod]
        public void BasicStoreTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var store = runtime.AddNode<StoredValue<int>>();
            var local = runtime.AddNode<LocalValue<int>>();
            var storeWrite = runtime.AddNode<DirectValueWrite<int>>();
            var localWrite = runtime.AddNode<DirectValueWrite<int>>();
            var addStore = runtime.AddNode<TestAddNodeInt>();
            var addLocal = runtime.AddNode<TestAddNodeInt>();
            var one = runtime.AddNode<ValueConstant<int>>();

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
