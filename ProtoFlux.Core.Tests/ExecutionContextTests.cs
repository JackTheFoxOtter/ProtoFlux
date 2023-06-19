using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class ExecutionContextTests
    {
        // Fills the context with 1's. This ensures that capturing the context properly overwrites all the necessary data
        // rather than leaving whatever is in and causing random issues
        static void FillContext(ExecutionContext context)
        {
            for (int i = 0; i < context.Values.Size; i++)
                context.Values.GetRawStack().Fill(0xFF);

            var stackFrame = context.GetRawStackFrame();

            stackFrame.Fill(new ExecutionContext.StackFrame()
            {
                valueBottom = int.MinValue,
                objectBottom = int.MinValue,

                pinCount = ushort.MaxValue,
                sourceFrame = ushort.MaxValue,

                valueStoreOffset = int.MinValue,
                objectStoreOffset = int.MinValue
            });
        }

        [TestMethod]
        public void CaptureContextPath()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var target = nestedRuntime.AddNode<TestAddNodeInt>();

            var nested = runtime.AddNestedNode(nestedRuntime);

            runtime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            var path = context.CaptureContextPath(out var rootRuntime);

            Assert.IsTrue(context.IsCurrentPath(rootRuntime, path));

            runtime.DoOnEachNode<TestAddNodeInt>((n, c) =>
            {
                path = c.CaptureContextPath(out rootRuntime);

                Assert.IsTrue(c.IsCurrentPath(rootRuntime, path));

            }, context);

            Assert.IsFalse(context.IsCurrentPath(rootRuntime, path));
        }

        [TestMethod]
        public void CaptureContextValues()
        {
            int evaluatedValue = 0;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ValueConstant<int>>();
            var const1 = runtime.AddNode<ValueConstant<int>>();
            var local = runtime.AddNode<LocalValue<int>>();
            var write0 = runtime.AddNode<ValueWrite<int>>();
            var write1 = runtime.AddNode<ValueWrite<int>>();
            var capture = runtime.AddNode<TestCaptureContextNode>();
            var eval = runtime.AddNode<TestEvaluateValueOnImpulseNode<int>>();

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

            FillContext(capturedContext);

            capture.TargetContext = capturedContext;

            runtime.BeginStackFrame(mainContext);
            runtime.ExecuteImpulseImport(0, mainContext);
            runtime.ExecuteImpulseImport(1, mainContext);
            runtime.EndStackFrame(mainContext);

            Assert.AreEqual(const1.Value, evaluatedValue, "Should get the second value, which was the last one written, after the context was captured");

            runtime.ExecuteImpulseImport(1, capturedContext);

            Assert.AreEqual(const0.Value, evaluatedValue, "Should get the first value, because the context was captured before the second value was written");
        }

        [TestMethod]
        public void CaptureContextObjects()
        {
            string evaluatedObject = null;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ObjectConstant<string>>();
            var const1 = runtime.AddNode<ObjectConstant<string>>();
            var local = runtime.AddNode<LocalObject<string>>();
            var write0 = runtime.AddNode<ObjectWrite<string>>();
            var write1 = runtime.AddNode<ObjectWrite<string>>();
            var capture = runtime.AddNode<TestCaptureContextNode>();
            var eval = runtime.AddNode<TestEvaluateObjectOnImpulseNode<string>>();

            const0.Value = "First";
            const1.Value = "Second";

            write0.Variable.Target = local;
            write0.Value.Source = const0;

            write1.Variable.Target = local;
            write1.Value.Source = const1;

            eval.Value.Source = local;
            eval.OnTriggered += v => evaluatedObject = v;

            runtime.AddImpulseImport(write0);
            write0.OnWritten.Target = capture;
            capture.Next.Target = write1;

            runtime.AddImpulseImport(eval);

            runtime.Rebuild();

            var mainContext = new ExecutionContext();
            var capturedContext = new ExecutionContext();

            FillContext(capturedContext);

            capture.TargetContext = capturedContext;

            runtime.BeginStackFrame(mainContext);
            runtime.ExecuteImpulseImport(0, mainContext);
            runtime.ExecuteImpulseImport(1, mainContext);
            runtime.EndStackFrame(mainContext);

            Assert.AreEqual(const1.Value, evaluatedObject, "Should get the second object, which was the last one written, after the context was captured");

            runtime.ExecuteImpulseImport(1, capturedContext);

            Assert.AreEqual(const0.Value, evaluatedObject, "Should get the first object, because the context was captured before the second value was written");
        }

        [TestMethod]
        public async Task AsyncResumption()
        {
            const int TEST_VALUE = 123;

            int evaluatedValue = 0;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var syncRelay = runtime.AddNode<ContinuationRelay>();
            var resumption = runtime.AddNode<TestAsyncResumptionNode>();
            var delay = runtime.AddNode<DelayTimeSpan>();
            var timespan = runtime.AddValueConstant(TimeSpan.FromMilliseconds(100));
            var eval = runtime.AddNode<TestEvaluateOnAsyncImpulseNode<int>>();
            var valueImport = runtime.AddValueImport<int>();
            runtime.AddImpulseImport(syncRelay);

            delay.Duration.Source = timespan;

            syncRelay.Next.Target = resumption;
            resumption.Next.Target = delay;
            delay.Next.Target = eval;

            eval.Value.Source = valueImport;

            eval.OnTriggered += async (v) => { await Task.Delay(50); evaluatedValue = v; };

            var mainContext = new ExecutionContext();
            var capturedContext = new ExecutionContext();

            FillContext(capturedContext);

            resumption.TargetContext = capturedContext;

            Assert.IsNull(runtime.ValidateImpulseConnections(), "Impulse flow is valid, sync flow can result in AsyncResumption");

            runtime.Rebuild();

            runtime.BeginStackFrame(mainContext);
            runtime.SetValueImport(0, TEST_VALUE, mainContext);
            runtime.ExecuteImpulseImport(0, mainContext);
            runtime.EndStackFrame(mainContext);

            await runtime.ExecuteAsyncResumption(resumption.Next, capturedContext);

            Assert.AreEqual(TEST_VALUE, evaluatedValue, "The async flow has finished and evaluated value properly");
        }

        [TestMethod]
        public void CaptureContextInNestedNode()
        {
            var capturedNestedValue = 0;
            var capturedRootValue = 0;

            var rootGroup = new NodeGroup("Root Group");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var nestedGroup = new NodeGroup("Nested Group");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var rootValue = rootRuntime.AddNode<ValueConstant<int>>();
            var rootRelaySetAndEval = rootRuntime.AddNode<ContinuationRelay>();
            var rootEval = rootRuntime.AddNode<TestEvaluateValueOnImpulseNode<int>>();

            rootEval.OnTriggered += v => capturedRootValue = v;

            rootRuntime.AddImpulseImport(rootRelaySetAndEval);

            var nestedValueImport = nestedRuntime.AddValueImport<int>();
            var nestedValue = nestedRuntime.AddNode<ValueConstant<int>>();
            var nestedWriteLocal = nestedRuntime.AddNode<ValueWrite<int>>();
            var nestedWriteStore = nestedRuntime.AddNode<ValueWrite<int>>();
            var nestedLocal = nestedRuntime.AddNode<LocalValue<int>>();
            var nestedCapture = nestedRuntime.AddNode<TestCaptureContextNode>();
            var nestedAdd0 = nestedRuntime.AddNode<TestAddNodeInt>();
            var nestedAdd1 = nestedRuntime.AddNode<TestAddNodeInt>();
            var nestedEval = nestedRuntime.AddNode<TestEvaluateValueOnImpulseNode<int>>();
            var nestedStore = nestedRuntime.AddNode<StoredValue<int>>();
            var nestedResumption = nestedRuntime.AddNode<TestResumptionNode>();
            var nestedExport = nestedRuntime.AddCallExport();

            nestedRuntime.AddImpulseImport(nestedWriteLocal);

            nestedResumption.Next.Target = nestedEval;

            nestedWriteLocal.Variable.Target = nestedLocal;
            nestedWriteLocal.Value.Source = nestedValue;
            nestedWriteLocal.OnWritten.Target = nestedWriteStore;

            nestedWriteStore.Variable.Target = nestedStore;
            nestedWriteStore.Value.Source = nestedAdd0;
            nestedWriteStore.OnWritten.Target = nestedCapture;

            nestedCapture.Next.Target = nestedEval;

            nestedAdd0.A.Source = nestedValueImport;
            nestedAdd0.B.Source = nestedLocal;

            nestedAdd1.A.Source = nestedAdd0;
            nestedAdd1.B.Source = nestedStore;

            nestedEval.Value.Source = nestedAdd1;

            nestedEval.OnTriggered += v => capturedNestedValue = v;

            nestedEval.Next.Target = nestedExport;

            nestedRuntime.AddExport(nestedAdd0);

            var nested = rootRuntime.AddNestedNode(nestedRuntime);

            rootRelaySetAndEval.Next.Target = nested.Operations.GetOperation(0);

            nested.Inputs.SetInputSource(0, rootValue);
            nested.Impulses.SetImpulseTarget(0, rootEval);

            rootEval.Value.Source = nested.Outputs.GetValueOutput<int>(0);

            Assert.IsNull(rootRuntime.ValidateImpulseConnections(), "RootRuntime has valid impulse flow");
            Assert.IsNull(nestedRuntime.ValidateImpulseConnections(), "NestedRuntime has valid impulse flow");

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var mainContext = new ExecutionContext();
            var capturedContext = new ExecutionContext();

            FillContext(capturedContext);

            rootValue.Value = 1;
            nestedValue.Value = 2;

            nestedCapture.TargetContext = capturedContext;

            rootRuntime.BeginStackFrame(mainContext);
            rootRuntime.ExecuteImpulseImport(0, mainContext);

            Assert.AreEqual((1 + 2) + (1 + 2), capturedNestedValue, "Initial value, with context capture.");
            Assert.AreEqual((1 + 2), capturedRootValue, "Initial value in root context");

            // Reset the value so we can distinguish scenario where the values are left-over from previous run
            capturedNestedValue = 0;
            capturedRootValue = 0;
            
            // Null it so the context doesn't get captured on this run
            nestedCapture.TargetContext = null;

            rootValue.Value = 3;
            nestedValue.Value = 4;

            rootRuntime.ExecuteImpulseImport(0, mainContext);

            Assert.AreEqual((3 + 4) + (3 + 4), capturedNestedValue, "New value, without context capture.");
            Assert.AreEqual((3 + 4), capturedRootValue, "New value in root context");

            capturedNestedValue = 0;
            capturedRootValue = 0;

            rootRuntime.EndStackFrame(mainContext);

            // Run the evaluation only in the captured context, this should produce the initial value
            rootRuntime.ExecuteResumption(nestedResumption.Next, capturedContext);

            Assert.AreEqual((1 + 2) + (3 + 4), capturedNestedValue, "Same value as first from the captured context, except the store, which is shared.");
            Assert.AreEqual((1 + 2), capturedRootValue, "Same value in root context as in the first");

            Assert.IsTrue(capturedContext.IsEmpty, "Captured context should be empty at this point due to the resumption completing.");
        }
    }
}
