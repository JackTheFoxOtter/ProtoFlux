using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class RelayTests
    {
        [TestMethod]
        public void ValueRelay()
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

            Assert.AreEqual(42, result);
        }

        [TestMethod]
        public void ObjectRelay()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var import = runtime.AddObjectImport<string>();
            var relay = runtime.AddNode<ObjectRelay<string>>();

            relay.Input.Source = import;

            runtime.AddExport(relay);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetObjectImport<string>(import, "Test", context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Objects.Pop<string>();

            Assert.AreEqual("Test", result);
        }

        [TestMethod]
        public void UnconnectedRelay()
        {
            var group = new NodeGroup("Test");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var call = runtime.AddNode<ExternalCall<ExecutionContext>>();
            var @if = runtime.AddNode<If>();
            var relay = runtime.AddNode<ContinuationRelay>();
            var @true = runtime.AddValueConstant(true);

            call.Target.Target = @if;
            @if.OnTrue.Target = relay;
            @if.Condition.Source = @true;

            Assert.IsNull(runtime.ValidateImpulseConnections());

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            call.Execute(context);

            runtime.EndStackFrame(context);
        }
    }
}