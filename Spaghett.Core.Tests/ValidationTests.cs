using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;
using System.Text;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class ValidationTests
    {
        [TestMethod]
        public void EvaluationLoop()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var relay0 = runtime.AddNode<ValueRelay<double>>();
            var relay1 = runtime.AddNode<ValueRelay<double>>();
            var import = runtime.AddValueImport<double>();
            runtime.AddExport(relay1);

            relay0.Input.Source = import;
            relay1.Input.Source = relay0;

            Assert.IsTrue(group.AreEvaluationConnectionsValid());

            relay0.Input.Source = relay1;

            Assert.IsFalse(group.AreEvaluationConnectionsValid());
        }

        [TestMethod]
        public void ImpulseLoop()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var relay0 = runtime.AddNode<ImpulseRelay>();
            var relay1 = runtime.AddNode<ImpulseRelay>();
            var export = runtime.AddImpulseExport();
            runtime.AddImpulseImport(relay0);

            relay0.Next.Target = relay1;
            relay1.Next.Target = export;

            Assert.IsTrue(group.AreImpulseConnectionsValid());

            relay1.Next.Target = relay0;

            Assert.IsFalse(group.AreImpulseConnectionsValid());
        }
    }
}
