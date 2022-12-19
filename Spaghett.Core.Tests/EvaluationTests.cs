using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class EvaluationTests
    {
        [TestMethod]
        public void BasicRelayTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var import = runtime.AddValueImport<int>();
            var relay = runtime.AddNode<ValueRelay<int>>();

            relay.Input.Source = import;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<int>(import, 42, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<int>();

            Assert.AreEqual(result, 42);
        }
    }
}