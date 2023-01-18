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

        // TODO!!! Finish this test
        /*[TestMethod]
        public void NestedChangeTracking()
        {
            var rootGroup = new NodeGroup("Root");
            var nestedGroup = new NodeGroup("Nested");
            var superNestedGroup = new NodeGroup("SuperNested");

            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var superNestedRuntime = superNestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var nestedImport = nestedRuntime.AddValueImport<int>();
            var superImport = superNestedRuntime.AddValueImport<int>();

            var nestedNest = nestedRuntime.AddNestedNode(superNestedRuntime);
            var superNest = superNestedRuntime.AddNestedNode(nestedRuntime);

            nestedNest.SetInputSource(0, nestedImport);
            superNest.SetInputSource(0, superImport);

            var nestedListener = nestedRuntime.AddNode<TestChangeListener>();
            nestedListener.A.Source = nestedNest.Outputs.AddValueOutput<int>();

            var nestedContinuous = nestedRuntime.AddNode<TestContinuousChange>();
            //nestedListener.B.Source = nestedContinuous.Output;

            nestedRuntime.AddExport(nestedListener.Output);
            superNestedRuntime.AddExport(superNest.Outputs.AddValueOutput<int>());

            var rootNest0 = rootRuntime.AddNestedNode(nestedRuntime);
            var rootNest1 = rootRuntime.AddNestedNode(nestedRuntime);
            var rootSuper0 = rootRuntime.AddNestedNode(superNestedRuntime);

            var rootChange0 = rootRuntime.AddNode<TestChangeSource>();
            var rootChange1 = rootRuntime.AddNode<TestChangeSource>();
            var rootListener = rootRuntime.AddNode<TestChangeListener>();

            rootNest0.SetInputSource(0, rootChange0.Output);
            rootNest1.SetInputSource(0, rootChange1.Output);
            rootSuper0.SetInputSource(0, rootNest1.GetOutput(0));

            rootListener.A.Source = rootNest0.Outputs.GetValueOutput<int>(0);
            rootListener.B.Source = rootSuper0.Outputs.GetValueOutput<int>(0);

            rootGroup.RebuildChangeTrackingData();
            Console.WriteLine(rootGroup.DebugChangeTrackingData());

            var changedNodes = new HashSet<ElementPath<INode>>();
            var changedOutput = new ElementPath<IOutput>(rootChange1.Output);
            rootGroup.OutputChanged(changedOutput, changedNodes);

            Console.WriteLine();

            foreach (var node in changedNodes)
                Console.WriteLine(node);
        }*/
    }
}
