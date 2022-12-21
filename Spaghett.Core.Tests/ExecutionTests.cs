using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class ExecutionTests
    {
        [TestMethod]
        public void TestImpulseFlow()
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

            runtime.AddImpulseImport(step0);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.ExecuteImpulseImport(0, context);

            Assert.AreEqual(3, sequence.Count);
            Assert.AreEqual(0, sequence[0]);
            Assert.AreEqual(1, sequence[1]);
            Assert.AreEqual(2, sequence[2]);
        }
    }
}
