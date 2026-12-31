using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class EvaluationTests
    {
        const float A_VALUE = 12.345f;
        const float B_VALUE = -0.345f;
        const float C_VALUE = 1024f;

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
        public void StringConcat()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ObjectConstant<string>>();
            var const1 = runtime.AddNode<ObjectConstant<string>>();
            var concat = runtime.AddNode<TestStringConcatNode>();

            const0.Value = "Test";
            const1.Value = "Blap";

            concat.A.Source = const0;
            concat.B.Source = const1;

            runtime.AddExport(concat);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Objects.Pop<string>();

            var expected = const0.Value + const1.Value;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void ObjectValueMix()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ObjectConstant<string>>();
            var const1 = runtime.AddNode<ObjectConstant<string>>();
            var concat = runtime.AddNode<TestStringConcatNode>();
            var length = runtime.AddNode<TestStringLength>();

            const0.Value = "Test";
            const1.Value = "Blap";
            length.String.Source = concat;

            concat.A.Source = const0;
            concat.B.Source = const1;

            runtime.AddExport(concat);
            runtime.AddExport(length);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var expected = const0.Value + const1.Value;

            Assert.AreEqual(expected.Length, context.Values.Pop<int>());
            Assert.AreEqual(expected, context.Objects.Pop<string>());
        }

        [TestMethod]
        public void Nullable()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var import = runtime.AddValueImport<int>();
            var pack = runtime.AddNode<PackNullable<int>>();
            var unpack = runtime.AddNode<UnpackNullable<int>>();
            var hasValue = runtime.AddNode<ValueConstant<bool>>();

            hasValue.Value = true;

            pack.Value.Source = import;
            pack.HasValue.Source = hasValue;

            unpack.Nullable.Source = pack;

            runtime.AddExport(unpack.Value);
            runtime.AddExport(unpack.HasValue);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<int>(import, 42, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var resultHasValue = context.Values.Pop<bool>();
            var resultValue = context.Values.Pop<int>();

            Assert.IsTrue(resultHasValue);
            Assert.AreEqual(42, resultValue);

            hasValue.Value = false;

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<int>(import, 42, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            resultHasValue = context.Values.Pop<bool>();
            resultValue = context.Values.Pop<int>();

            Assert.IsFalse(resultHasValue);
            Assert.AreEqual(default(int), resultValue);
        }

        [TestMethod]
        public void ExplicitEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var import = runtime.AddValueImport<int>();
            var relay0 = runtime.AddNode<ValueRelay<int>>();
            var add0 = runtime.AddNode<TestAddNodeInt>();
            var add1 = runtime.AddNode<TestAddNodeInt>();
            var relay1 = runtime.AddNode<ValueRelay<int>>();

            var evalPoint0 = runtime.AddNode<ValueEvaluationPoint<int>>();
            var evalPoint1 = runtime.AddNode<ValueEvaluationPoint<int>>();
            var evalPoint2 = runtime.AddNode<ValueEvaluationPoint<int>>();

            evalPoint0.Input.Source = add0;
            evalPoint1.Input.Source = add1;
            evalPoint2.Input.Source = relay0;

            relay0.Input.Source = import;
            add0.A.Source = relay0;
            add0.B.Source = relay0;
            add1.A.Source = add0;
            add1.B.Source = relay0;
            relay1.Input.Source = add1;

            runtime.AddExport(add0);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.SetValueImport<int>(import, 1, context);
            runtime.RunEvaluation(context);

            int result;

            result = context.Values.Pop<int>();
            Assert.AreEqual(2, result, "Implicit evaluation");

            result = runtime.EvaluateValue<int>(add0, context);
            Assert.AreEqual(2, result, "Explicit evaluation - first add");

            result = runtime.EvaluateValue<int>(add1, context);
            Assert.AreEqual(3, result, "Explicit evaluation - second add");

            result = runtime.EvaluateValue<int>(relay0, context);
            Assert.AreEqual(1, result, "Explicit evaluation - relay");

            runtime.EndStackFrame(context);

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void ExplicitEvaluationWithMultiplex()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var valueA = runtime.AddValueConstant(42);
            var valueB = runtime.AddValueConstant(420);
            var multiplex = runtime.AddNode<ValueMultiplex<int>>();
            var evalPoint = runtime.AddNode<TestEvaluateValueOnCall<int>>();

            multiplex.Inputs.AddInput(valueA);
            multiplex.Inputs.AddInput(valueB);

            evalPoint.Value.Source = multiplex.Output;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            var result = evalPoint.TestEvaluate(context);

            runtime.EndStackFrame(context);

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void ExplicitValueEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ValueConstant<float>>();
            var const1 = runtime.AddNode<ValueConstant<float>>();
            var condition = runtime.AddNode<ValueConstant<bool>>();
            var evalPoint = runtime.AddNode<ValueEvaluationPoint<float>>();

            var conditional = runtime.AddNode<ValueConditional<float>>();

            const0.Value = A_VALUE;
            const1.Value = B_VALUE;

            conditional.OnTrue.Source = const0;
            conditional.OnFalse.Source = const1;
            conditional.Condition.Source = condition;

            evalPoint.Input.Source = conditional;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            Assert.AreEqual(B_VALUE, runtime.EvaluateValue<float>(conditional, context));
            runtime.EndStackFrame(context);

            condition.Value = true;

            runtime.BeginStackFrame(context);
            Assert.AreEqual(A_VALUE, runtime.EvaluateValue<float>(conditional, context));
            runtime.EndStackFrame(context);

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void ExplicitObjectEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var const0 = runtime.AddNode<ObjectConstant<string>>();
            var const1 = runtime.AddNode<ObjectConstant<string>>();
            var condition = runtime.AddNode<ValueConstant<bool>>();
            var evalPoint = runtime.AddNode<ObjectEvaluationPoint<string>>();

            var conditional = runtime.AddNode<ObjectConditional<string>>();

            const0.Value = "True";
            const1.Value = "False";

            conditional.OnTrue.Source = const0;
            conditional.OnFalse.Source = const1;
            conditional.Condition.Source = condition;

            evalPoint.Input.Source = conditional;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            Assert.AreEqual("False", runtime.EvaluateObject<string>(conditional, context));
            runtime.EndStackFrame(context);

            condition.Value = true;

            runtime.BeginStackFrame(context);
            Assert.AreEqual("True", runtime.EvaluateObject<string>(conditional, context));
            runtime.EndStackFrame(context);

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void SimpleAddition()
        {
            TestAddition(A_VALUE, B_VALUE, runtime =>
            {
                var a = runtime.AddValueImport<float>();
                var b = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNodeFloat>();

                add.A.Source = a;
                add.B.Source = b;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, A_VALUE, context);
                runtime.SetValueImport<float>(1, B_VALUE, context);
            });
        }

        [TestMethod]
        public void AdditionDefaultA()
        {
            TestAddition(TestAddNodeFloat.DEFAULT_A_VALUE, B_VALUE, runtime =>
            {
                var b = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNodeFloat>();

                add.B.Source = b;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, B_VALUE, context);
            });
        }

        [TestMethod]
        public void AdditionDefaultB()
        {
            TestAddition(A_VALUE, 0f, runtime =>
            {
                var a = runtime.AddValueImport<float>();

                var add = runtime.AddNode<TestAddNodeFloat>();

                add.A.Source = a;

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
                runtime.SetValueImport<float>(0, A_VALUE, context);
            });
        }

        [TestMethod]
        public void AdditionDefaultAB()
        {
            TestAddition(TestAddNodeFloat.DEFAULT_A_VALUE, 0f, runtime =>
            {
                var add = runtime.AddNode<TestAddNodeFloat>();

                var relay = runtime.AddNode<ValueRelay<float>>();

                relay.Input.Source = add;

                runtime.AddExport(relay);
            },
            (runtime, context) =>
            {
            });
        }

        [TestMethod]
        public void DefaultStruct()
        {
            TestStruct TEST_VALUE = new TestStruct(7, -3);

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var explicitValue = runtime.AddNode<ValueConstant<TestStruct>>();
            var explicitNode = runtime.AddNode<TestDefaultStructNode>();
            var implicitNode = runtime.AddNode<TestDefaultStructNode>();

            explicitValue.Value = TEST_VALUE;

            explicitNode.Value.Source = explicitValue;

            runtime.AddExport(implicitNode);
            runtime.AddExport(explicitNode);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<TestStruct>();
            var implicitResult = context.Values.Pop<TestStruct>();

            Assert.AreEqual(TEST_VALUE * TestDefaultStructNode.MULTIPLIER, explicitResult, "Explicit result (non-default)");
            Assert.AreEqual(TestDefaultStructNode.DEFAULT * TestDefaultStructNode.MULTIPLIER, implicitResult, "Implicit result (using default)");
        }

        [TestMethod]
        public void ArgumentListDefault()
        {
            const int EXPLICIT_VALUE = 10;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var sum = runtime.AddNode<TestArgumentListDefaultValue>();
            var explicitValue = runtime.AddValueConstant<int>(EXPLICIT_VALUE);

            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();

            runtime.AddExport(sum);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<int>();

            Assert.AreEqual(TestArgumentListDefaultValue.DEFAULT * 3 + EXPLICIT_VALUE * 2, explicitResult);
        }

        [TestMethod]
        public void InputListDefault()
        {
            const int EXPLICIT_VALUE = 10;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var sum = runtime.AddNode<TestInputListDefaultValue>();
            var explicitValue = runtime.AddValueConstant<int>(EXPLICIT_VALUE);

            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();

            runtime.AddExport(sum);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<int>();

            Assert.AreEqual(TestInputListDefaultValue.DEFAULT * 3 + EXPLICIT_VALUE * 2, explicitResult);
        }

        [TestMethod]
        public void ArgumentListDefaultProperty()
        {
            const int EXPLICIT_VALUE = 10;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var sum = runtime.AddNode<TestArgumentListDefaultValueProperty>();
            var explicitValue = runtime.AddValueConstant<int>(EXPLICIT_VALUE);

            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();

            runtime.AddExport(sum);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<int>();

            Assert.AreEqual(TestArgumentListDefaultValueProperty.DEFAULT * 3 + EXPLICIT_VALUE * 2, explicitResult);
        }

        [TestMethod]
        public void InputListDefaultProperty()
        {
            const int EXPLICIT_VALUE = 10;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var sum = runtime.AddNode<TestInputListDefaultValueProperty>();
            var explicitValue = runtime.AddValueConstant<int>(EXPLICIT_VALUE);

            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();
            sum.Inputs.AddInput(explicitValue);
            sum.Inputs.AddInput();

            runtime.AddExport(sum);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<int>();

            Assert.AreEqual(TestInputListDefaultValueProperty.DEFAULT * 3 + EXPLICIT_VALUE * 2, explicitResult);
        }

        [TestMethod]
        public void DefaultStructInherited()
        {
            TestStruct TEST_VALUE = new TestStruct(7, -3);

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var explicitValue = runtime.AddNode<ValueConstant<TestStruct>>();
            var explicitNode = runtime.AddNode<TestDefaultStructDerived>();
            var implicitNode = runtime.AddNode<TestDefaultStructDerived>();

            explicitValue.Value = TEST_VALUE;

            explicitNode.Value.Source = explicitValue;

            runtime.AddExport(implicitNode);
            runtime.AddExport(explicitNode);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<TestStruct>();
            var implicitResult = context.Values.Pop<TestStruct>();

            Assert.AreEqual(TEST_VALUE * TestDefaultStructDerived.MULTIPLIER, explicitResult, "Explicit result (non-default)");
            Assert.AreEqual(TestDefaultStructDerived.DEFAULT * TestDefaultStructDerived.MULTIPLIER, implicitResult, "Implicit result (using default)");
        }

        [TestMethod]
        public void DefaultStructConditional()
        {
            TestStruct TEST_VALUE = new TestStruct(7, -3);

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var explicitValue = runtime.AddNode<ValueConstant<TestStruct>>();
            var explicitNode = runtime.AddNode<TestDefaultConditionalStructNode>();
            var implicitNode = runtime.AddNode<TestDefaultConditionalStructNode>();

            explicitValue.Value = TEST_VALUE;

            explicitNode.Value.Source = explicitValue;

            runtime.AddExport(implicitNode);
            runtime.AddExport(explicitNode);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var explicitResult = context.Values.Pop<TestStruct>();
            var implicitResult = context.Values.Pop<TestStruct>();

            Assert.AreEqual(TEST_VALUE * TestDefaultConditionalStructNode.MULTIPLIER, explicitResult, "Explicit result (non-default)");
            Assert.AreEqual(TestDefaultConditionalStructNode.DEFAULT * TestDefaultConditionalStructNode.MULTIPLIER, implicitResult, "Implicit result (using default)");
        }

        [TestMethod]
        public async Task DefaultValueInAsyncFlow()
        {
            // This test is Sharkmare's fault :3
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var asyncNode = runtime.AddNode<TestAsyncDefaultValueNode>();
            var eval = runtime.AddNode<TestEvaluateValueOnImpulseNode<int>>();
            runtime.AddAsyncImpulseImport(asyncNode);

            eval.Value.Source = asyncNode.OutputValue;
            asyncNode.Call.Target = eval;

            int evaluatedValue = -1;

            eval.OnTriggered += v => evaluatedValue = v;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            await runtime.ExecuteAsyncImpulseImport(0, context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(TestAsyncDefaultValueNode.DEFAULT_VALUE * TestAsyncDefaultValueNode.MULTIPLIER, evaluatedValue);
        }

        void TestAddition(float a, float b,
            Action<ExecutionRuntime<ExecutionContext>> setupNodes,
            Action<ExecutionRuntime<ExecutionContext>, ExecutionContext> setupContext)
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            setupNodes(runtime);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            setupContext(runtime, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            var result = context.Values.Pop<float>();

            Assert.AreEqual(result, a + b);
        }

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
        public void MultiValueConditionalEvaluation()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var a = runtime.AddNode<ValueConstant<float>>();
            var b = runtime.AddNode<ValueConstant<float>>();
            var c = runtime.AddNode<ValueConstant<float>>();
            var c0 = runtime.AddNode<ValueConstant<bool>>();
            var c1 = runtime.AddNode<ValueConstant<bool>>();
            var conditional0 = runtime.AddNode<TestConditionalNode>();
            var conditional1 = runtime.AddNode<TestConditionalNode>();
            var add = runtime.AddNode<TestAddNodeFloat>();

            runtime.AddExport(add);

            a.Value = A_VALUE;
            b.Value = B_VALUE;
            c.Value = C_VALUE;

            conditional0.False.Source = conditional1;
            conditional0.True.Source = b;
            conditional0.Condition.Source = c0;

            conditional1.False.Source = a;
            conditional1.True.Source = c;
            conditional1.Condition.Source = c1;

            add.A.Source = a;
            add.B.Source = conditional0;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual(A_VALUE + A_VALUE, context.Values.Pop<float>());

            c0.Value = true;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual(A_VALUE + B_VALUE, context.Values.Pop<float>());

            c1.Value = true;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual(A_VALUE + B_VALUE, context.Values.Pop<float>());

            c0.Value = false;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);
            Assert.AreEqual(A_VALUE + C_VALUE, context.Values.Pop<float>());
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

        [TestMethod]
        public void MultiOutput()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var v = runtime.AddNode<ValueConstant<float>>();
            var node = runtime.AddNode<TestMultiOutputNode>();

            v.Value = A_VALUE;
            node.N.Source = v;

            runtime.AddExport(node.A);
            runtime.AddExport(node.B);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            // Remember that values are on stack, so they need to be popped in the opposite order
            Assert.AreEqual(A_VALUE * TestMultiOutputNode.B_FACTOR, context.Values.Pop<float>());
            Assert.AreEqual(A_VALUE * TestMultiOutputNode.A_FACTOR, context.Values.Pop<float>());

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void CombinedEvaluationTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var multi = runtime.AddNode<TestMultiOutputNode>();
            var conditional = runtime.AddNode<TestConditionalNode>();
            var condition = runtime.AddNode<ValueConstant<bool>>();
            var value = runtime.AddNode<ValueConstant<float>>();
            var add = runtime.AddNode<TestAddNodeFloat>();

            runtime.AddExport(conditional);
            runtime.AddExport(add);

            multi.N.Source = value;
            value.Value = A_VALUE;

            conditional.True.Source = multi.A;
            conditional.False.Source = multi.B;
            conditional.Condition.Source = condition;

            add.A.Source = conditional;
            add.B.Source = multi.A;

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(A_VALUE * TestMultiOutputNode.B_FACTOR +
                A_VALUE * TestMultiOutputNode.A_FACTOR, context.Values.Pop<float>());

            Assert.AreEqual(A_VALUE * TestMultiOutputNode.B_FACTOR, context.Values.Pop<float>());

            condition.Value = true;

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(A_VALUE * TestMultiOutputNode.A_FACTOR +
                A_VALUE * TestMultiOutputNode.A_FACTOR, context.Values.Pop<float>());

            Assert.AreEqual(A_VALUE * TestMultiOutputNode.A_FACTOR, context.Values.Pop<float>());

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void MultiInput()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var multiInput = runtime.AddNode<TestMultiInputNode>();

            var source0 = runtime.AddNode<ValueConstant<float>>();
            var source1 = runtime.AddNode<ValueConstant<float>>();
            var source2 = runtime.AddNode<ValueConstant<float>>();
            var source3 = runtime.AddNode<ValueConstant<float>>();
            var testSource0 = runtime.AddNode<ValueConstant<bool>>();
            var testSource1 = runtime.AddNode<ValueConstant<bool>>();

            source0.Value = 1f;
            source1.Value = 2f;
            source2.Value = 3f;
            source3.Value = 4f;
            testSource0.Value = true;

            // These inputs don't do anything to affect computation, but add them as a test
            multiInput.EvenMoreInputs.AddInput<float>(source0);
            multiInput.EvenMoreInputs.AddInput<float>(source0);
            multiInput.EvenMoreInputs.AddInput<float>(source3);

            var input0 = multiInput.Inputs.AddInput<float>(source0);
            var input1 = multiInput.Inputs.AddInput<float>(source1);
            var input2 = multiInput.Inputs.AddInput<float>(source2);
            var input3 = multiInput.Inputs.AddInput<float>(source3);
            var testInput0 = multiInput.MoreInputs.AddInput<bool>(testSource0);
            var testInput1 = multiInput.MoreInputs.AddInput<bool>(testSource1);

            runtime.AddExport(multiInput);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual((1f + 2f + 3f + 4f) * -1f, context.Values.Pop<float>());

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void DynamicOutput()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var multiInput = runtime.AddNode<TestMultiInputNode>();
            var multiOutput = runtime.AddNode<TestDynamicOutputNode>();

            runtime.AddExport(multiInput);

            var output0 = multiOutput.OutputList.AddValueOutput<float>();
            var output1 = multiOutput.OutputList.AddValueOutput<float>();
            var output2 = multiOutput.OutputList.AddValueOutput<float>();
            var output3 = multiOutput.OutputList.AddValueOutput<float>();

            multiInput.Inputs.AddInput(output0);
            multiInput.Inputs.AddInput(output1);
            multiInput.Inputs.AddInput(output2);
            multiInput.Inputs.AddInput(output3);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            float result = 0f;

            for (int i = 0; i < multiOutput.OutputList.Count; i++)
                result += i * TestDynamicOutputNode.OUTPUT_FACTOR;

            Assert.AreEqual(result, context.Values.Pop<float>());

            var output4 = multiOutput.OutputList.AddValueOutput<float>();
            var output5 = multiOutput.OutputList.AddValueOutput<float>();

            multiInput.Inputs.AddInput(output4);
            multiInput.Inputs.AddInput(output5);

            runtime.Rebuild();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            result = 0f;

            for (int i = 0; i < multiOutput.OutputList.Count; i++)
                result += i * TestDynamicOutputNode.OUTPUT_FACTOR;

            Assert.AreEqual(result, context.Values.Pop<float>());

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void NestedNode()
        {
            var rootGroup = new NodeGroup("RootGroup");
            var rootRuntime = rootGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var rootConst = rootRuntime.AddValueConstant(4f);

            var nestedGroup = new NodeGroup("Nested");
            var nestedRuntime = nestedGroup.AddRuntime<ExecutionRuntime<ExecutionContext>>();
            var import = nestedRuntime.AddValueImport<float>();
            var mul = nestedRuntime.AddNode<TestMultiplyNode>();

            mul.A.Source = import;
            mul.B.Source = import;

            nestedRuntime.AddExport(mul);

            var nested = rootRuntime.AddNestedNode(nestedRuntime);
            nested.Inputs.SetInputSource(0, rootConst);

            rootRuntime.AddExport(nested.Outputs.GetValueOutput<float>(0));

            rootRuntime.Rebuild();
            nestedRuntime.Rebuild();

            var context = new ExecutionContext();

            rootRuntime.BeginStackFrame(context);
            rootRuntime.RunEvaluation(context);
            rootRuntime.EndStackFrame(context);

            Assert.AreEqual(rootConst.Value * rootConst.Value, context.Values.Pop<float>());

            Helper.AssertCleanContext(context);
        }

        [TestMethod]
        public void NestedEvaluationFactorial()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var conditional = runtime.AddNode<TestConditionalNode>();
            var one = runtime.AddNode<ValueConstant<float>>();
            var multiply = runtime.AddNode<TestMultiplyNode>();
            var comparison = runtime.AddNode<TestComparisonNode>();
            var minusOne = runtime.AddNode<ValueConstant<float>>();
            var nested = runtime.AddNode<NestedNode<ExecutionContext>>();
            var add = runtime.AddNode<TestAddNodeFloat>();

            var import = runtime.AddValueImport<float>();
            runtime.AddExport(conditional);

            nested.Target = runtime;
            nested.MapTarget();

            one.Value = 1f;
            minusOne.Value = -1f;

            conditional.False.Source = one;
            conditional.Condition.Source = comparison;

            comparison.A.Source = import;
            comparison.B.Source = one;

            conditional.True.Source = multiply;

            multiply.A.Source = import;
            multiply.B.Source = nested.Outputs.GetValueOutput<float>(0);

            nested.Inputs.SetInputSource(0, add);

            add.A.Source = import;
            add.B.Source = minusOne;

            runtime.Rebuild();

            var context = new ExecutionContext();

            for(int i = 0; i < 20; i++)
            {
                runtime.BeginStackFrame(context);
                runtime.SetValueImport(import, (float)i, context);
                runtime.RunEvaluation(context);
                runtime.EndStackFrame(context);

                Assert.AreEqual(Helper.Factorial(i), context.Values.Pop<float>());

                Helper.AssertCleanContext(context, $"Expecting clean. Run Index: {i}");
            }

            Helper.AssertCleanContext(context, "Expecting clean after all runs");
        }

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

            string result = null;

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

        [TestMethod]
        public void ValueLocalsCleanup()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var write = runtime.AddNode<TestWriteValueOutputNode<int>>();
            var value = runtime.AddNode<ValueConstant<int>>();

            value.Value = 42;
            write.Input.Source = value;

            runtime.AddImpulseImport(write);
            runtime.AddExport(write.Output);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(0, context.Values.Pop<int>(), "Initially the value should be null, because we have a clean context");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(value.Value, context.Values.Pop<int>(), "We have sent an impulse, which wrote the value, should not be null");

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(0, context.Values.Pop<int>(), "We didn't pulse this time, context should be clean again with no lingering values");
        }

        [TestMethod]
        public void ObjectLocalsCleanup()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var write = runtime.AddNode<TestWriteObjectOutputNode<string>>();
            var value = runtime.AddNode<ObjectConstant<string>>();

            value.Value = "Test";
            write.Input.Source = value;

            runtime.AddImpulseImport(write);
            runtime.AddExport(write.Output);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(null, context.Objects.Pop<string>(), "Initially the value should be null, because we have a clean context");

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(value.Value, context.Objects.Pop<string>(), "We have sent an impulse, which wrote the value, should not be null");

            runtime.BeginStackFrame(context);
            runtime.RunEvaluation(context);
            runtime.EndStackFrame(context);

            Assert.AreEqual(null, context.Objects.Pop<string>(), "We didn't pulse this time, context should be clean again with no lingering values");
        }

        [TestMethod]
        public void MultiOutputMultiRead()
        {
            // This particular test case is the PILK MACHINE'S FAULT

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExtendedExecutionContext>>();

            var n0_multiOutput = runtime.AddNode<TestMultiOutputNode>();                               
            var n1_mul0 = runtime.AddNode<TestMultiplyNode>();                                         
            var n2_eval0 = runtime.AddNode<ExternalValueDisplay<ExtendedExecutionContext, float>>();   
            var n3_mul1 = runtime.AddNode<TestMultiplyNode>();                                         
            var n4_eval1 = runtime.AddNode<ExternalValueDisplay<ExtendedExecutionContext, bool>>();    
            var n5_latch0 = runtime.AddNode<TestValueLatch<float>>();                                  
            var n6_eval2 = runtime.AddNode<ExternalValueDisplay<ExtendedExecutionContext, float>>();   
            var n7_input0 = runtime.AddNode<ExternalValueInput<ExtendedExecutionContext, float>>();                                   
            var n8_input1 = runtime.AddNode<ExternalValueInput<ExtendedExecutionContext, float>>();                                   
            var n9_latch1 = runtime.AddNode<TestValueLatch<float>>();                                       
            var n10_input2 = runtime.AddNode<ExternalValueInput<ExtendedExecutionContext, float>>();                                   
            var n11_input3 = runtime.AddNode<ExternalValueInput<ExtendedExecutionContext, float>>();                                   
            var n12_eq0 = runtime.AddNode<ValueEquals<float>>();                                        
            var n13_eq1 = runtime.AddNode<ValueEquals<float>>();                                        
            var n14_input4 = runtime.AddNode<ExternalValueInput<ExtendedExecutionContext, float>>();                                 
            var n15_relay0 = runtime.AddNode<ValueRelay<float>>();                                      
            var n16_relay1 = runtime.AddNode<ValueRelay<float>>();                                      
            var n17_relay2 = runtime.AddNode<ValueRelay<float>>();                                      
            var n18_relay3 = runtime.AddNode<ValueRelay<float>>();                                      
            var n19_and = runtime.AddNode<TestAndNode>();                                               

            // 0
            n0_multiOutput.N.Source = n8_input1;

            // 1
            n1_mul0.A.Source = n11_input3;
            n1_mul0.B.Source = n9_latch1;

            // 2
            n2_eval0.Input.Source = n3_mul1;

            // 3
            n3_mul1.A.Source = n5_latch0;
            n3_mul1.B.Source = n10_input2;

            // 4
            n4_eval1.Input.Source = n19_and;

            // 5
            n5_latch0.Value.Source = n15_relay0;  // MultiOutput.B
            n5_latch0.Dummy.Source = n7_input0;

            // 6
            n6_eval2.Input.Source = n1_mul0;

            // 9
            n9_latch1.Value.Source = n17_relay2; // MultiOutput.B
            n9_latch1.Dummy.Source = n7_input0;

            // 12
            n12_eq0.A.Source = n9_latch1;   // MultiOutput.A
            n12_eq0.B.Source = n16_relay1;  // MultiOutput.A

            // 13
            n13_eq1.A.Source = n18_relay3;  // MultiOutput.B
            n13_eq1.B.Source = n5_latch0;   // MultiOutput.B

            // 15
            n15_relay0.Input.Source = n0_multiOutput.B;

            // 16
            n16_relay1.Input.Source = n17_relay2; // MultiOutput.A

            // 17
            n17_relay2.Input.Source = n0_multiOutput.A;

            // 18
            n18_relay3.Input.Source = n15_relay0; // MultiOutput.B

            // 19
            n19_and.A.Source = n12_eq0;
            n19_and.B.Source = n13_eq1;

            n8_input1.SetValue(2);

            runtime.Rebuild();

            var context = new ExtendedExecutionContext();

            // Store the values in the latches
            runtime.BeginStackFrame(context);
            runtime.DoOnEachNode<TestValueLatch<float>>((n,c) => n.Store(c), context);
            runtime.EndStackFrame(context);

            runtime.BeginStackFrame(context);
            var result = runtime.EvaluateValue<bool>(n4_eval1.Input.Source, context);
            runtime.EndStackFrame(context);

            Assert.IsTrue(result);
        }
    }
}