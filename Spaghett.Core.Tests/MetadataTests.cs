using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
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
    }
}
