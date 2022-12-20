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
            const float A_VALUE = 12.345f;
            const float B_VALUE = -0.345f;

            TestAddition(A_VALUE, B_VALUE, runtime =>
            {
                var a = runtime.AddValueImport<float>();
                var b = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNode>();

                add.A.Source = a;
                add.B.Source = b;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, A_VALUE, context);
                runtime.SetValueImport<float>(1, B_VALUE, context);
            });
        }

        [TestMethod]
        public void TestAdditionDefaultA()
        {
            const float B_VALUE = -0.345f;

            TestAddition(TestAddNode.DEFAULT_A_VALUE, B_VALUE, runtime =>
            {
                var b = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNode>();

                add.B.Source = b;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, B_VALUE, context);
            });
        }

        [TestMethod]
        public void TestAdditionDefaultB()
        {
            const float A_VALUE = 12.345f;

            TestAddition(A_VALUE, 0f, runtime =>
            {
                var a = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNode>();

                add.A.Source = a;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, A_VALUE, context);
            });
        }

        [TestMethod]
        public void TestAdditionDefaultAB()
        {
            TestAddition(TestAddNode.DEFAULT_A_VALUE, 0f, runtime =>
            {
                var add = runtime.AddNode<TestAddNode>();

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
            });
        }

        void TestAddition(float a, float b, 
            Action<ExecutionRuntime<ExecutionContext>> setupNodes,
            Action<ExecutionRuntime<ExecutionContext>, ExecutionContext> setupContext)
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            setupNodes(runtime);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            setupContext(runtime, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<float>();

            Assert.AreEqual(result, a + b);
        }
    }
}