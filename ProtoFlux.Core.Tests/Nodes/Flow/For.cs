using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class ForTests
    {
        [TestMethod]
        public void BasicOperation()
        {
            var sequence = new List<int>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var startStep = runtime.AddNode<TestImpulseNode>();
            var testFor = runtime.AddNode<For>();
            var iterations = runtime.AddNode<ValueConstant<int>>();
            var eval = runtime.AddNode<TestEvaluateValueOnImpulseNode<int>>();
            var loopStart = runtime.AddNode<TestImpulseNode>();
            var loopEnd = runtime.AddNode<TestImpulseNode>();

            loopStart.OnTriggered += () => sequence.Add(-1);
            loopEnd.OnTriggered += () => sequence.Add(-2);
            eval.OnTriggered += value => sequence.Add(value);

            startStep.Next.Target = testFor;

            testFor.Count.Source = iterations;

            testFor.LoopStart.Target = loopStart;
            testFor.LoopEnd.Target = loopEnd;
            testFor.LoopIteration.Target = eval;

            eval.Value.Source = testFor.Iteration;

            runtime.AddImpulseImport(startStep);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            iterations.Value = 5;
            runtime.ExecuteImpulseImport(0, context);

            iterations.Value = 10;
            runtime.ExecuteImpulseImport(0, context);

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
