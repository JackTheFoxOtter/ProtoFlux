using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class NullCoalesceTests
    {
        [TestMethod]
        public void MultiNullCoalesce()
        {
            // This test is Cyro's fault :3
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExtendedExecutionContext>>();

            var coalesce = runtime.AddNode<MultiNullCoalesce<string>>();
            var input0 = runtime.AddNode<ExternalObjectInput<ExtendedExecutionContext, string>>();
            var input1 = runtime.AddNode<ExternalObjectInput<ExtendedExecutionContext, string>>();
            var display = runtime.AddNode<ExternalObjectDisplay<ExtendedExecutionContext, string>>();

            coalesce.Operands.AddInput(input0);
            coalesce.Operands.AddInput(input1);

            input1.SetValue("Test");

            string? result = null;

            display.Input.Source = coalesce;
            display.OnDisplay += (v, c) => result = v;

            runtime.Rebuild();

            var context = new ExtendedExecutionContext();

            runtime.BeginStackFrame(context);
            display.Changed(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("Test", result);

            input0.SetValue("First");

            runtime.BeginStackFrame(context);
            display.Changed(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual("First", result);
        }
    }
}