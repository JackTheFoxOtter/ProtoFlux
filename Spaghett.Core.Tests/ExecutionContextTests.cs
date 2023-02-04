using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class ExecutionContextTests
    {
        [TestMethod]
        public void CaptureContext()
        {
            int evaluatedValue = 0;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ValueConstant<int>>();
            var const1 = runtime.AddNode<ValueConstant<int>>();
            var local = runtime.AddNode<LocalValue<int>>();
            var write0 = runtime.AddNode<DirectValueWrite<int>>();
            var write1 = runtime.AddNode<DirectValueWrite<int>>();
            var capture = runtime.AddNode<TestCaptureContextNode>();
            var eval = runtime.AddNode<TestEvaluateOnImpulseNode<int>>();

            const0.Value = 42;
            const1.Value = 420;

            write0.Variable.Target = local;
            write0.Value.Source = const0;

            write1.Variable.Target = local;
            write1.Value.Source = const1;

            eval.Value.Source = local;
            eval.OnTriggered += v => evaluatedValue = v;

            runtime.AddImpulseImport(write0);
            write0.OnWritten.Target = capture;
            capture.Next.Target = write1;

            runtime.AddImpulseImport(eval);

            runtime.Rebuild();

            var mainContext = new ExecutionContext();
            var capturedContext = new ExecutionContext();

            capture.TargetContext = capturedContext;

            runtime.BeginStackFrame(mainContext);
            runtime.ExecuteImpulseImport(0, mainContext);
            runtime.ExecuteImpulseImport(1, mainContext);
            runtime.EndStackFrame(mainContext);

            Assert.AreEqual(const1.Value, evaluatedValue, "Should get the second value, which was the last one written, after the context was captured");

            runtime.ExecuteImpulseImport(1, capturedContext);

            Assert.AreEqual(const0.Value, evaluatedValue, "Should get the first value, because the context was captured before the second value was written");
        }
    }
}
