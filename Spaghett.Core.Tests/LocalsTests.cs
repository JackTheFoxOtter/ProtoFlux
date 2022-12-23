using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;


namespace Spaghett.Core.Tests
{
    [TestClass]
    public class LocalsTests
    {
        [TestMethod]
        public void BasicLocalTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var local = runtime.AddNode<LocalValue<int>>();
            var write = runtime.AddNode<ValueWrite<int>>();
            var source = runtime.AddNode<ValueConstant<int>>();
            var add = runtime.AddNode<TestAddNodeInt>();
            var onWritten = runtime.AddNode<TestEvaluateOnImpulseNode<int>>();

            write.Value.Source = source;
            write.Variable.Target = local;
            write.OnWritten.Target = onWritten;

            onWritten.Value.Source = add;

            add.A.Source = source;
            add.B.Source = local;

            runtime.AddImpulseImport(write);
            runtime.AddExport(add);

            int onWrittenValue = -1;

            onWritten.OnTriggered += value => onWrittenValue = value;

            var context = new ExecutionContext();

            runtime.Rebuild();

            runtime.BeginStackFrame(context);

            source.Value = 4;
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);

            Assert.AreEqual(4 + 4, onWrittenValue);
            Assert.AreEqual(4 + 4, context.Values.Pop<int>());

            source.Value = 42;
            runtime.RunEvaluation(context);

            Assert.AreEqual(4 + 42, context.Values.Pop<int>());

            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);

            Assert.AreEqual(42 + 42, onWrittenValue);
            Assert.AreEqual(42 + 42, context.Values.Pop<int>());

            runtime.EndStackFrame(context);
        }
    }
}
