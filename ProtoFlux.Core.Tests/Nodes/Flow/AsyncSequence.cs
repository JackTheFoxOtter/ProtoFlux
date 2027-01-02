using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class AsyncSequenceTests
    {
        [TestMethod]
        public async Task BasicOperation()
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
            await runtime.ExecuteAsyncImpulseImport(0, context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(3, sequence.Count);
            Assert.AreEqual(0, sequence[0]);
            Assert.AreEqual(1, sequence[1]);
            Assert.AreEqual(2, sequence[2]);
        }
    }
}
