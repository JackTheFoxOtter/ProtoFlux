using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class AsyncForTests
    {
        [TestMethod]
        public async Task BasicOperation()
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
            await runtime.ExecuteAsyncImpulseImport(0, context);

            iterations.Value = 10;
            await runtime.ExecuteAsyncImpulseImport(0, context);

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
    }
}
