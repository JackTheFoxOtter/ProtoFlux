using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class ConditionalTests
    {
        const float A_VALUE = 12.345f;
        const float B_VALUE = -0.345f;

        [TestMethod]
        public void ConditionalValueEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var a = runtime.AddValueImport<float>();
            var b = runtime.AddValueImport<float>();
            var condition = runtime.AddValueImport<bool>();

            var conditional = runtime.AddNode<ValueConditional<float>>();

            conditional.OnTrue.Source = a;
            conditional.OnFalse.Source = b;
            conditional.Condition.Source = condition;

            runtime.AddExport(conditional);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<float>(a, A_VALUE, context);
            runtime.SetValueImport<float>(b, B_VALUE, context);
            runtime.SetValueImport<bool>(condition, false, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<float>();

            Assert.AreEqual(B_VALUE, result);

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<float>(a, A_VALUE, context);
            runtime.SetValueImport<float>(b, B_VALUE, context);
            runtime.SetValueImport<bool>(condition, true, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            result = context.Values.Pop<float>();

            Assert.AreEqual(A_VALUE, result);

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<float>(a, A_VALUE, context);
            runtime.SetValueImport<float>(b, B_VALUE, context);
            runtime.SetValueImport<bool>(condition, false, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            result = context.Values.Pop<float>();

            Assert.AreEqual(B_VALUE, result);
        }

        [TestMethod]
        public void ConditionalObjectEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var a = runtime.AddObjectImport<string>();
            var b = runtime.AddObjectImport<string>();
            var condition = runtime.AddValueImport<bool>();

            var conditional = runtime.AddNode<ObjectConditional<string>>();

            conditional.OnTrue.Source = a;
            conditional.OnFalse.Source = b;
            conditional.Condition.Source = condition;

            runtime.AddExport(conditional);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetObjectImport<string>(a, "A", context);
            runtime.SetObjectImport<string>(b, "B", context);
            runtime.SetValueImport<bool>(condition, false, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Objects.Pop<string>();

            Assert.AreEqual("B", result);

            runtime.BeginStackFrame(context);
            runtime.SetObjectImport<string>(a, "A", context);
            runtime.SetObjectImport<string>(b, "B", context);
            runtime.SetValueImport<bool>(condition, true, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            result = context.Objects.Pop<string>();

            Assert.AreEqual("A", result);

            runtime.BeginStackFrame(context);
            runtime.SetObjectImport<string>(a, "A", context);
            runtime.SetObjectImport<string>(b, "B", context);
            runtime.SetValueImport<bool>(condition, false, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            result = context.Objects.Pop<string>();

            Assert.AreEqual("B", result);
        }

        [TestMethod]
        public void MultiObjectConditionalEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var a = runtime.AddNode<ObjectConstant<string>>();
            var b = runtime.AddNode<ObjectConstant<string>>();
            var c = runtime.AddNode<ObjectConstant<string>>();
            var c0 = runtime.AddNode<ValueConstant<bool>>();
            var c1 = runtime.AddNode<ValueConstant<bool>>();
            var conditional0 = runtime.AddNode<ObjectConditional<string>>();
            var conditional1 = runtime.AddNode<ObjectConditional<string>>();
            var add = runtime.AddNode<TestStringConcatNode>();

            runtime.AddExport(add);

            a.Value = "A";
            b.Value = "B";
            c.Value = "C";

            conditional0.OnFalse.Source = conditional1;
            conditional0.OnTrue.Source = b;
            conditional0.Condition.Source = c0;

            conditional1.OnFalse.Source = a;
            conditional1.OnTrue.Source = c;
            conditional1.Condition.Source = c1;

            add.A.Source = a;
            add.B.Source = conditional0;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual("AA", context.Objects.Pop<string>());

            c0.Value = true;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual("AB", context.Objects.Pop<string>());

            c1.Value = true;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual("AB", context.Objects.Pop<string>());

            c0.Value = false;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual("AC", context.Objects.Pop<string>());
        }
    }
}