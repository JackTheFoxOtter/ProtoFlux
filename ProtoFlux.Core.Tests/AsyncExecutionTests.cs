using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class AsyncExecutionTests
    {
        [TestMethod]
        public async Task AsyncImpulseFlow()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var step0 = runtime.AddNode<TestAsyncImpulseNode>();
            var step1 = runtime.AddNode<TestAsyncImpulseNode>();
            var step2 = runtime.AddNode<TestAsyncImpulseNode>();

            step0.OnTriggered += async () => { sequence.Add(0); Console.WriteLine("Step 0"); await Task.Delay(50); };
            step1.OnTriggered += async () => { sequence.Add(1); Console.WriteLine("Step 1"); await Task.Delay(50); };
            step2.OnTriggered += async () => { sequence.Add(2); Console.WriteLine("Step 2"); await Task.Delay(50); };

            step0.Next.Target = step1;
            step1.Next.Target = step2;

            runtime.AddImpulseImport(step0, true);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);
            runtime.EndStackFrame(context);

            Assert.AreEqual(3, sequence.Count);
            Assert.AreEqual(0, sequence[0]);
            Assert.AreEqual(1, sequence[1]);
            Assert.AreEqual(2, sequence[2]);
        }

        [TestMethod]
        public async Task AsyncImportWithSyncNodes()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var step0 = runtime.AddNode<TestImpulseNode>();
            var step1 = runtime.AddNode<TestImpulseNode>();
            var step2 = runtime.AddNode<TestImpulseNode>();

            step0.OnTriggered += () => sequence.Add(0);
            step1.OnTriggered += () => sequence.Add(1);
            step2.OnTriggered += () => sequence.Add(2);

            step0.Next.Target = step1;
            step1.Next.Target = step2;

            runtime.AddImpulseImport(step0, true);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            // This will complete pretty much synchronously, because there are no actual awaits in the sequence
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);
            runtime.EndStackFrame(context);

            Assert.AreEqual(3, sequence.Count);
            Assert.AreEqual(0, sequence[0]);
            Assert.AreEqual(1, sequence[1]);
            Assert.AreEqual(2, sequence[2]);
        }

        [TestMethod]
        public async Task MixedImpulsedFlow()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var step0 = runtime.AddNode<TestAsyncImpulseNode>();
            var step1 = runtime.AddNode<TestAsyncImpulseNode>();
            var step2 = runtime.AddNode<TestImpulseNode>();
            var step3 = runtime.AddNode<TestImpulseNode>();
            var step4 = runtime.AddNode<TestAsyncImpulseNode>();
            var step5 = runtime.AddNode<TestAsyncImpulseNode>();

            step0.OnTriggered += async () => { sequence.Add(0); Console.WriteLine("Step 0"); await Task.Delay(50); };
            step1.OnTriggered += async () => { sequence.Add(1); Console.WriteLine("Step 1"); await Task.Delay(50); };
            step2.OnTriggered += () => { sequence.Add(2); Console.WriteLine("Step 2"); };
            step3.OnTriggered += () => { sequence.Add(3); Console.WriteLine("Step 3"); };
            step4.OnTriggered += async () => { sequence.Add(4); Console.WriteLine("Step 4"); await Task.Delay(50); };
            step5.OnTriggered += async () => { sequence.Add(5); Console.WriteLine("Step 5"); await Task.Delay(50); };

            step0.Next.Target = step1;
            step1.Next.Target = step2;
            step2.Next.Target = step3;
            step3.Next.Target = step4;
            step4.Next.Target = step5;

            runtime.AddImpulseImport(step0, true);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);
            runtime.EndStackFrame(context);

            Assert.AreEqual(6, sequence.Count);

            for(int i = 0; i < sequence.Count; i++)
                Assert.AreEqual(i, sequence[i]);
        }

        [TestMethod]
        public async Task AsyncForLoop()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var startStep = runtime.AddNode<TestAsyncImpulseNode>();
            var testFor = runtime.AddNode<AsyncFor>();
            var iterations = runtime.AddNode<ValueConstant<int>>();
            var eval = runtime.AddNode<TestEvaluateOnAsyncImpulseNode<int>>();
            var loopStart = runtime.AddNode<TestAsyncImpulseNode>();
            var loopEnd = runtime.AddNode<TestAsyncImpulseNode>();

            loopStart.OnTriggered += async () => { sequence.Add(-1); Console.WriteLine("Loop Start"); await Task.Delay(50); };
            loopEnd.OnTriggered += async () => { sequence.Add(-2); Console.WriteLine("Loop End"); await Task.Delay(50); };
            eval.OnTriggered += async value => { sequence.Add(value); Console.WriteLine($"Loop Iteration: {value}"); await Task.Delay(50); };

            startStep.Next.Target = testFor;

            testFor.Count.Source = iterations;

            testFor.LoopStart.Target = loopStart;
            testFor.LoopEnd.Target = loopEnd;
            testFor.LoopIteration.Target = eval;

            eval.Value.Source = testFor.Iteration;

            runtime.AddImpulseImport(startStep, true);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            iterations.Value = 5;
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);

            iterations.Value = 10;
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);

            runtime.EndStackFrame(context);

            Assert.AreEqual(7 + 12, sequence.Count);

            int idx = 0;

            Assert.AreEqual(-1, sequence[idx++], "First Loop Start");

            for (int i = 0; i < 5; i++)
                Assert.AreEqual(i, sequence[idx++], "First Loop Iteration");

            Assert.AreEqual(-2, sequence[idx++], "First Loop End");

            Assert.AreEqual(-1, sequence[idx++], "Second Loop Start");

            for (int i = 0; i < 10; i++)
                Assert.AreEqual(i, sequence[idx++], "Second Loop Iteration");

            Assert.AreEqual(-2, sequence[idx++], "Second Loop End");
        }

        [TestMethod]
        public async Task AsyncCallList()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var step0 = runtime.AddNode<TestAsyncImpulseNode>();
            var step1 = runtime.AddNode<TestAsyncImpulseNode>();
            var step2 = runtime.AddNode<TestAsyncImpulseNode>();

            step0.OnTriggered += async () => { sequence.Add(0); Console.WriteLine("Step 0"); await Task.Delay(50); };
            step1.OnTriggered += async () => { sequence.Add(1); Console.WriteLine("Step 1"); await Task.Delay(50); };
            step2.OnTriggered += async () => { sequence.Add(2); Console.WriteLine("Step 2"); await Task.Delay(50); };

            var asyncSequence = runtime.AddNode<AsyncSequence>();

            asyncSequence.Calls.AddImpulse(step0);
            asyncSequence.Calls.AddImpulse(step1);
            asyncSequence.Calls.AddImpulse(step2);

            runtime.AddAsyncImpulseImport(asyncSequence);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            await runtime.ExecuteAsyncImpulseImport(0, context).ConfigureAwait(false);
            runtime.EndStackFrame(context);

            Assert.AreEqual(3, sequence.Count);
            Assert.AreEqual(0, sequence[0]);
            Assert.AreEqual(1, sequence[1]);
            Assert.AreEqual(2, sequence[2]);
        }
    }
}
