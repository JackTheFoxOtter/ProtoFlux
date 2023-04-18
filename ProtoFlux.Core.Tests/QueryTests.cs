using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ProtoFlux.Core.Tests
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

        [TestMethod]
        public void NestedEnumerationTest()
        {
            var group0 = new NodeGroup("Group0");
            var group1 = new NodeGroup("Group1");
            var group2 = new NodeGroup("Group2");

            var runtime0 = group0.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var runtime1 = group1.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var runtime2 = group2.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var node0 = runtime0.AddNode<TestAssignableNode>();
            var node1 = runtime1.AddNode<TestAssignableNode>();
            var node2 = runtime2.AddNode<TestAssignableNode>();

            var nested0 = runtime0.AddNestedNode(runtime1);
            var nested1 = runtime1.AddNestedNode(runtime2);

            // Make infinite loop to make sure the breaking of infinite loops works as well
            var nested2 = runtime2.AddNestedNode(runtime0);

            group0.ForeachNode<ITestAssignableNode>((node, context) => node.SetValue(context.CurrentDepth), true);

            Assert.AreEqual(0, node0.Value, "Node 0 from Group 0");
            Assert.AreEqual(1, node1.Value, "Node 1 from Group 0");
            Assert.AreEqual(2, node2.Value, "Node 2 from Group 0");

            // start from a different depth level
            group1.ForeachNode<ITestAssignableNode>((node, context) => node.SetValue(context.CurrentDepth), true);

            Assert.AreEqual(2, node0.Value, "Node 0 from Group 1");
            Assert.AreEqual(0, node1.Value, "Node 1 from Group 1");
            Assert.AreEqual(1, node2.Value, "Node 2 from Group 1");
        }
    }
}
