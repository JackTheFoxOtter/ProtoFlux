using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;
using ProtoFlux.Core.TestNodes;
using System.Text;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class LocalsTests
    {
        [TestMethod]
        public void BasicLocalTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var local = runtime.AddNode<LocalValue<int>>();
            var write = runtime.AddNode<DirectValueWrite<int>>();
            var source = runtime.AddNode<ValueConstant<int>>();
            var add = runtime.AddNode<TestAddNodeInt>();
            var onWritten = runtime.AddNode<TestEvaluateValueOnImpulseNode<int>>();

            write.Value.Source = source;
            write.Variable.Target = local;
            write.OnWritten.Target = onWritten;

            onWritten.Value.Source = add;

            add.A.Source = source;
            add.B.Source = local;

            runtime.AddImpulseImport(write);
            runtime.AddExport(add);

            int onWrittenValue = -1;

            onWritten.OnTriggered += value => onWrittenValue = value;

            var context = new ExecutionContext();

            runtime.Rebuild();

            runtime.BeginStackFrame(context);

            source.Value = 4;
            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);

            Assert.AreEqual(4 + 4, onWrittenValue);
            Assert.AreEqual(4 + 4, context.Values.Pop<int>());

            source.Value = 42;
            runtime.RunEvaluation(context);

            Assert.AreEqual(4 + 42, context.Values.Pop<int>());

            runtime.ExecuteImpulseImport(0, context);
            runtime.RunEvaluation(context);

            Assert.AreEqual(42 + 42, onWrittenValue);
            Assert.AreEqual(42 + 42, context.Values.Pop<int>());

            runtime.EndStackFrame(context);
        }

        [TestMethod]
        public void IterativeFactorialTest()
        {
            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var range = runtime.AddNode<RangeLoopInt>();
            var mul = runtime.AddNode<TestMultiplyNode>();
            var oneInt = runtime.AddNode<ValueConstant<int>>();
            var oneFloat = runtime.AddNode<ValueConstant<float>>();
            var writeMul = runtime.AddNode<DirectValueWrite<float>>();
            var writeOne = runtime.AddNode<DirectValueWrite<float>>();
            var storage = runtime.AddNode<LocalValue<float>>();
            var trueValue = runtime.AddNode<ValueConstant<bool>>();

            var n = runtime.AddValueImport<int>();

            trueValue.Value = true;

            oneInt.Value = 1;
            oneFloat.Value = 1;

            writeOne.Value.Source = oneFloat;
            writeOne.Variable.Target = storage;

            writeMul.Value.Source = mul;
            writeMul.Variable.Target = storage;

            mul.A.Source = storage;

            // this will put a cast in front
            runtime.ConnectInput(mul, nameof(mul.B), range.Current, false);

            range.Start.Source = n;
            range.End.Source = oneInt;

            range.LoopStart.Target = writeOne;
            range.LoopIteration.Target = writeMul;

            runtime.AddExport(storage);
            runtime.AddImpulseImport(range);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);

            for(int i = 1; i < 20; i++)
            {
                runtime.SetValueImport(n, i, context);
                runtime.ExecuteImpulseImport(0, context);
                runtime.RunEvaluation(context);

                var result = context.Values.Pop<float>();
                var reference = Helper.Factorial(i);

                Assert.AreEqual(reference, result, reference * 0.01f);
            }

            runtime.EndStackFrame(context);
        }
    }
}
