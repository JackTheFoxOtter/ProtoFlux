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

            context.ClearStores();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(1, context.Values.Pop<int>(), "Local - Iteration Reset");
            Assert.AreEqual(1, context.Values.Pop<int>(), "Store - Iteration Reset");
        }

        [TestMethod]
        public void InheritedStore()
        {
            const float TEST_VALUE = 42.42f;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var store = runtime.AddNode<TestDerivedStore>();
            var relay = runtime.AddNode<ValueRelay<float>>();

            relay.Input.Source = store;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.DoOnEachNode<TestDerivedStore>((n, c) => n.SetLocal(TEST_VALUE, c), context);

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(TEST_VALUE, context.Values.Pop<float>());
        }
    }
}
