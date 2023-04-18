using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text.RegularExpressions;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class MetadataTests
    {
        [TestMethod]
        public void IfMetadata()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(If));

            Assert.AreEqual(1, metadata.FixedInputCount, "Fixed Input Count");
            Assert.AreEqual(2, metadata.FixedImpulseCount, "Fixed Impulse Count");
            Assert.AreEqual(0, metadata.FixedCallCount, "Fixed Call Count");
            Assert.AreEqual(2, metadata.FixedContinuationCount, "Fixed Continuation Count");
            Assert.AreEqual(1, metadata.FixedOperationCount, "Fixed Operation Count");
        }

        [TestMethod]
        public void ForMetadata()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(For));

            Assert.AreEqual(2, metadata.FixedInputCount, "Fixed Input Count");
            Assert.AreEqual(3, metadata.FixedImpulseCount, "Fixed Impulse Count");
            Assert.AreEqual(2, metadata.FixedCallCount, "Fixed Call Count");
            Assert.AreEqual(1, metadata.FixedContinuationCount, "Fixed Continuation Count");
            Assert.AreEqual(1, metadata.FixedOperationCount, "Fixed Operation Count");
        }

        [TestMethod]
        public void ImpulseMultiplexer()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(ImpulseMultiplexer));

            Assert.AreEqual(1, metadata.FixedInputCount, "Fixed Input Count");
            Assert.AreEqual(0, metadata.FixedImpulseCount, "Fixed Impulse Count");
            Assert.AreEqual(0, metadata.FixedCallCount, "Fixed Call Count");
            Assert.AreEqual(0, metadata.FixedContinuationCount, "Fixed Continuation Count");
            Assert.AreEqual(1, metadata.FixedOperationCount, "Fixed Operation Count");
            Assert.AreEqual(1, metadata.DynamicImpulseCount, "Dynamic Impulse Count");
            Assert.AreEqual(0, metadata.DynamicOperationCount, "Dynamic Operation Count");
        }

        [TestMethod]
        public void ImpulseDemultiplexer()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(ImpulseDemultiplexer));

            Assert.AreEqual(0, metadata.FixedInputCount, "Fixed Input Count");
            Assert.AreEqual(1, metadata.FixedOutputCount, "Fixed Output Count");
            Assert.AreEqual(1, metadata.FixedImpulseCount, "Fixed Impulse Count");
            Assert.AreEqual(0, metadata.FixedCallCount, "Fixed Call Count");
            Assert.AreEqual(1, metadata.FixedContinuationCount, "Fixed Continuation Count");
            Assert.AreEqual(0, metadata.FixedOperationCount, "Fixed Operation Count");
            Assert.AreEqual(0, metadata.DynamicImpulseCount, "Dynamic Impulse Count");
            Assert.AreEqual(1, metadata.DynamicOperationCount, "Dynamic Operation Count");
        }

        [TestMethod]
        public void ImpulseOrder()
        {
            var node = new DelayTimeSpan();

            Assert.AreEqual(nameof(node.Next), node.GetImpulseName(0), "Inherited impulse must go first");
            Assert.AreEqual(nameof(node.OnTriggered), node.GetImpulseName(1), "Impulse defined on derived class must go second");
        }

        [TestMethod]
        public void FixedGlobalRefs()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(GlobalToValueOutput<int>));

            Assert.AreEqual(0, metadata.FixedInputCount, "Fixed Input Count");
            Assert.AreEqual(1, metadata.FixedOutputCount, "Fixed Output Count");
            Assert.AreEqual(1, metadata.FixedGlobalRefCount, "Fixed GlobalRef Count");
            Assert.AreEqual(0, metadata.FixedImpulseCount, "Fixed Impulse Count");
            Assert.AreEqual(0, metadata.FixedCallCount, "Fixed Call Count");
            Assert.AreEqual(0, metadata.FixedContinuationCount, "Fixed Continuation Count");
            Assert.AreEqual(0, metadata.FixedOperationCount, "Fixed Operation Count");
        }

        [TestMethod]
        public void TestGenericArguments()
        {
            var metadata = NodeMetadataHelper.GetMetadata(typeof(TestGlobalDerived<int>));

            Assert.AreEqual(1, metadata.FixedGlobalRefCount, "Should have one GlobalRef");
            Assert.AreEqual(typeof(List<int>), metadata.FixedGlobalRefs[0].ValueType);

            var group = new NodeGroup("Test");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var node = runtime.AddNode<TestGlobalDerived<int>>();

            Assert.AreEqual(typeof(GlobalRef<List<int>>), ((object)node.Data).GetType());
        }
    }
}
