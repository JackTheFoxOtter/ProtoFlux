using Spaghett.Core;
using Spaghett.Runtimes.Execution;
using Spaghett.Runtimes.Execution.Nodes;
using ExecutionContext = Spaghett.Runtimes.Execution.ExecutionContext;
using Spaghett.Core.TestNodes;

namespace Spaghett.Core.Tests
{
    [TestClass]
    public class OverloadTests
    {
        [TestMethod]
        public void SimpleOverload()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var inputFloat = runtime.AddNode<ValueConstant<float>>();
            var inputInt = runtime.AddNode<ValueConstant<int>>();
            var addInt = runtime.AddNode<TestAddNodeInt>();

            runtime.AddExport(addInt);

            inputFloat.Value = 0.42f;
            inputInt.Value = 42;

            var overload = runtime.ConnectInput(addInt, nameof(addInt.A), inputInt);

            Assert.AreEqual(null, overload);

            overload = runtime.ConnectInput(addInt, nameof(addInt.B), inputFloat);

            Assert.AreNotEqual(null, overload);

            var addFloat = overload.GetSwappedNode(addInt);

            Assert.AreNotEqual(addInt, addFloat);
            Assert.AreEqual(typeof(TestAddNodeFloat), addFloat.GetType());

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(inputFloat.Value + inputInt.Value, context.Values.Pop<float>());
        }

        [TestMethod]
        public void GenericOverloadTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var inputByte = runtime.AddNode<ValueConstant<byte>>();
            var inputFloat = runtime.AddNode<ValueConstant<float>>();
            var inputInt = runtime.AddNode<ValueConstant<int>>();
            var intRelay = runtime.AddNode<ValueRelay<int>>();

            runtime.AddExport(intRelay);

            inputByte.Value = 4;
            inputFloat.Value = 0.42f;
            inputInt.Value = 42;

            var overload = runtime.ConnectInput(intRelay, nameof(intRelay.Input), inputInt);

            Assert.AreEqual(null, overload);

            overload = runtime.ConnectInput(intRelay, nameof(intRelay.Input), inputByte);

            Assert.AreNotEqual(null, overload);

            var byteRelay = overload.GetSwappedNode(intRelay);

            Assert.AreEqual(typeof(ValueRelay<byte>), byteRelay.GetType());

            overload = runtime.ConnectInput(byteRelay, nameof(intRelay.Input), inputFloat);

            Assert.AreNotEqual(null, overload);

            var floatRelay = overload.GetSwappedNode(byteRelay);

            Assert.AreEqual(typeof(ValueRelay<float>), floatRelay.GetType());

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(inputFloat.Value, context.Values.Pop<float>());
        }
    }
}
