using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using ProtoFlux.Runtimes.DSP.Array;

namespace ProtoFlux.Core.Tests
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

            Assert.AreEqual(1, group.ContinuousChanges.Count, "Should have just 1 continous change");
            Assert.AreEqual(2, group.ActiveChangeSources.Count, "Should have 2 relevant change sources");

            Assert.IsTrue(group.ActiveChangeSources.Contains(new ElementPath<IOutput>(changeA.Output)));
            Assert.IsTrue(group.ActiveChangeSources.Contains(new ElementPath<IOutput>(changeB.Output)));

            var changedNodes = new HashSet<ElementPath<INode>>();

            group.OutputChanged(new ElementPath<IOutput>(changeA.Output), changedNodes);

            Assert.AreEqual(1, changedNodes.Count, "Only one node should be changed");

            Assert.AreEqual(listener1, group.ContinuousChanges[0].element);
            Assert.AreEqual(listener0, changedNodes.First().element);

            listener1.B.Source = changeC.Output;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(3, group.ActiveChangeSources.Count, "Should now have 3 relevant change sources with continous source gone");

            Assert.IsTrue(group.ActiveChangeSources.Contains(new ElementPath<IOutput>(changeA.Output)));
            Assert.IsTrue(group.ActiveChangeSources.Contains(new ElementPath<IOutput>(changeB.Output)));
            Assert.IsTrue(group.ActiveChangeSources.Contains(new ElementPath<IOutput>(changeC.Output)));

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

        [TestMethod]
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

            Assert.AreEqual(2, rootGroup.ActiveChangeSources.Count, "Both change sources should be relevant now");
            Assert.IsTrue(rootGroup.ActiveChangeSources.Contains(new ElementPath<IOutput>(rootChange0.Output)));
            Assert.IsTrue(rootGroup.ActiveChangeSources.Contains(new ElementPath<IOutput>(rootChange1.Output)));

            Assert.AreEqual(0, rootGroup.ContinuousChanges.Count, "There should be no continous changes at this point");

            var changedNodes = new HashSet<ElementPath<INode>>();
            var changedOutput = new ElementPath<IOutput>(rootChange1.Output);

            rootGroup.OutputChanged(changedOutput, changedNodes);

            Assert.AreEqual(3, changedNodes.Count, "There should be 3 affected nodes");

            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(nestedListener, rootNest1)));
            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(nestedListener, rootSuper0, superNest)));
            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(rootListener)));

            changedOutput = new ElementPath<IOutput>(rootChange0.Output);
            rootGroup.OutputChanged(changedOutput, changedNodes);

            Assert.AreEqual(4, changedNodes.Count, "There should be 4 affected nodes now");

            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(nestedListener, rootNest0)));
            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(nestedListener, rootNest1)));
            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(nestedListener, rootSuper0, superNest)));
            Assert.IsTrue(changedNodes.Contains(new ElementPath<INode>(rootListener)));

            // Plug in a continous change in the nested listener, which should make 4 continous changes now
            nestedListener.B.Source = nestedContinuous.Output;

            nestedGroup.MarkChangeTrackingDirty();
            rootGroup.MarkChangeTrackingDirty();
            rootGroup.RebuildChangeTrackingData();

            Assert.AreEqual(0, rootGroup.ActiveChangeSources.Count, "There should be no active change sources, since all is continous");
            Assert.AreEqual(4, rootGroup.ContinuousChanges.Count, "There should be 4 continuous changes at this point.");

            Assert.IsTrue(rootGroup.ContinuousChanges.Contains(new ElementPath<INode>(rootListener)));
            Assert.IsTrue(rootGroup.ContinuousChanges.Contains(new ElementPath<INode>(nestedListener, rootNest0)));
            Assert.IsTrue(rootGroup.ContinuousChanges.Contains(new ElementPath<INode>(nestedListener, rootNest1)));
            Assert.IsTrue(rootGroup.ContinuousChanges.Contains(new ElementPath<INode>(nestedListener, rootSuper0, superNest)));
        }

        [TestMethod]
        public void DynamicChangeOutput()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var dynamicChange = runtime.AddNode<TestDynamicChangeSource>();
            var listener = runtime.AddNode<TestChangeListener>();

            listener.A.Source = dynamicChange.Output;

            dynamicChange.OutputChangeType = OutputChangeSource.Passthrough;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(0, group.ContinuousChanges.Count, "Should have no continuous changes");
            Assert.AreEqual(0, group.ActiveChangeSources.Count, "Should have no change sources");

            dynamicChange.OutputChangeType = OutputChangeSource.Individual;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(0, group.ContinuousChanges.Count, "Should have no continuous changes");
            Assert.AreEqual(1, group.ActiveChangeSources.Count, "Should have an active change source");

            dynamicChange.OutputChangeType = OutputChangeSource.Continuous;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(1, group.ContinuousChanges.Count, "Should have a continuous change source");
            Assert.AreEqual(0, group.ActiveChangeSources.Count, "Should have no change sources");
        }

        [TestMethod]
        public void DynamicChangeListening()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var individualChange = runtime.AddNode<TestChangeSource>();
            var continuousChange = runtime.AddNode<TestContinuousChange>();
            var listener = runtime.AddNode<TestDynamicChangeListener>();

            listener.A.Source = continuousChange.Output;
            listener.B.Source = individualChange.Output;

            listener.AListensToChanges = true;
            listener.BListensToChanges = true;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(1, group.ContinuousChanges.Count, "Both inputs are listening, so it gets continuous changes");
            Assert.AreEqual(0, group.ActiveChangeSources.Count, "The individual change should be ignored here");

            listener.AListensToChanges = false;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(0, group.ContinuousChanges.Count, "We are no longer listening on the input that gets continuous change");
            Assert.AreEqual(1, group.ActiveChangeSources.Count, "Should have an active change source from the second input");

            listener.BListensToChanges = false;

            group.MarkChangeTrackingDirty();
            group.RebuildChangeTrackingData();

            Assert.AreEqual(0, group.ContinuousChanges.Count, "Node is no longer listening at all");
            Assert.AreEqual(0, group.ActiveChangeSources.Count, "Node is no longer listening at all");
        }

        [TestMethod]
        public void NoListeners()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var changeA = runtime.AddNode<TestChangeSource>();
            var changeB = runtime.AddNode<TestChangeSource>();

            var node = runtime.AddNode<TestAddNodeInt>();

            node.A.Source = changeA.Output;
            node.B.Source = changeB.Output;

            group.RebuildChangeTrackingData();

            Assert.IsTrue(group.ChangeTrackingBuilt);
            Assert.AreEqual(0, group.ContinuousChanges.Count);
            Assert.AreEqual(0, group.ActiveChangeSources.Count);

            var changedNodes = new HashSet<ElementPath<INode>>();

            group.OutputChanged(new ElementPath<IOutput>(changeA.Output), changedNodes);
            group.OutputChanged(new ElementPath<IOutput>(changeB.Output), changedNodes);

            Assert.AreEqual(0, changedNodes.Count);
        }
    }
}
