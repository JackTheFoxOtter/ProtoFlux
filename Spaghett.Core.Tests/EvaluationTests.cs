using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class EvaluationTests
    {
        [TestMethod]
        public void BasicRelayTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var import = runtime.AddValueImport<int>();
            var relay = runtime.AddNode<ValueRelay<int>>();

            relay.Input.Source = import;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<int>(import, 42, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<int>();

            Assert.AreEqual(result, 42);
        }

        [TestMethod]
        public void TestAddition()
        {
            const float VALUE_A = 12.345f;
            const float VALUE_B = -0.345f;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var a = runtime.AddValueImport<float>();
            var b = runtime.AddValueImport<float>();

            var add = runtime.AddNode<TestAddNode>();

            add.A.Source = a;
            add.B.Source = b;

            var relay = runtime.AddNode<ValueRelay<float>>();

            relay.Input.Source = add;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<float>(a, VALUE_A, context);
            runtime.SetValueImport<float>(b, VALUE_B, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<float>();

            Assert.AreEqual(result, VALUE_A + VALUE_B);
        }
    }
}