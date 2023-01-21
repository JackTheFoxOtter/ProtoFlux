using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class QueryTests
    {
        [TestMethod]
        public void SimpleEnumerationTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var node0 = runtime.AddNode<TestAssignableNode>();
            var node1 = runtime.AddNode<TestAssignableNode>();
            var node2 = runtime.AddNode<TestAssignableNode>();

            runtime.AddExport(node2);
            runtime.AddExport(node1);
            runtime.AddExport(node0);

            runtime.Rebuild();

            int count = 0;

            group.ForeachNode<ITestAssignableNode>((node, context) => node.SetValue(count++), true);

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(0, context.Values.Pop<int>());
            Assert.AreEqual(1, context.Values.Pop<int>());
            Assert.AreEqual(2, context.Values.Pop<int>());

            // Run again, this time it should use the cached data
            group.ForeachNode<ITestAssignableNode>((node, context) => node.SetValue(count++), true);

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(3, context.Values.Pop<int>());
            Assert.AreEqual(4, context.Values.Pop<int>());
            Assert.AreEqual(5, context.Values.Pop<int>());
        }
    }
}
