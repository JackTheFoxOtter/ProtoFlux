using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;
using Spaghett.Runtimes.DSP.Array;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class ChangeTracking
    {
        [TestMethod]
        public void SimpleChangeTrackingTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var changeA = runtime.AddNode<TestChangeSource>();
            var changeB = runtime.AddNode<TestChangeSource>();
            var changeC = runtime.AddNode<TestChangeSource>();
            var continuous = runtime.AddNode<TestContinuousChange>();
            var listener0 = runtime.AddNode<TestChangeListener>();
            var listener1 = runtime.AddNode<TestChangeListener>();

            listener0.A.Source = changeA.Output;
            listener0.B.Source = changeB.Output;
            listener1.A.Source = listener0.Output;
            listener1.B.Source = continuous.Output;

            group.RebuildChangeTrackingData();

            var changedNodes = new HashSet<ElementPath<INode>>();

            group.OutputChanged(new ElementPath<IOutput>(changeA.Output), changedNodes);

            Assert.AreEqual(1, group.ContinuousChanges.Count);
            Assert.AreEqual(1, changedNodes.Count);

            Assert.AreEqual(listener1, group.ContinuousChanges[0].element);
            Assert.AreEqual(listener0, changedNodes.First().element);

            listener1.B.Source = changeC.Output;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            changedNodes.Clear();
            group.OutputChanged(new ElementPath<IOutput>(changeA.Output), changedNodes);

            Assert.AreEqual(0, group.ContinuousChanges.Count);
            Assert.AreEqual(2, changedNodes.Count);

            Assert.IsTrue(changedNodes.Any(n => n.element == listener0));
            Assert.IsTrue(changedNodes.Any(n => n.element == listener1));

            changedNodes.Clear();
            group.OutputChanged(new ElementPath<IOutput>(changeB.Output), changedNodes);

            Assert.AreEqual(2, changedNodes.Count);

            Assert.IsTrue(changedNodes.Any(n => n.element == listener0));
            Assert.IsTrue(changedNodes.Any(n => n.element == listener1));

            changedNodes.Clear();
            group.OutputChanged(new ElementPath<IOutput>(changeC.Output), changedNodes);

            Assert.AreEqual(1, changedNodes.Count);

            Assert.IsTrue(changedNodes.Any(n => n.element == listener1));
        }
    }
}
