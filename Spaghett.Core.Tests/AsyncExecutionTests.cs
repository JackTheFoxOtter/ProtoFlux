using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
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
    }
}
