using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP.Array
{
    [NodeOverload("Core.Add")]
    public class TestAddArraysNode : DSP_Array_Node
    {
        public ValueInput<float> A;
        public ValueInput<float> B;

        public readonly ValueOutput<float> Output;

        public override void Collect(DSP_BuildContext context, Span<bool> mask)
        {

        }

        public override void Process(DSP_Array_Context context)
        {
            Console.WriteLine("Adding arrays " + this.GetHashCode());

            var inputA = A.GetInputBuffer(context);
            var inputB = B.GetInputBuffer(context);

            var output = Output.GetOutputBufferOrReuse(context);

            for (int i = 0; i < output.Length; i++)
                output[i] = inputA[i] + inputB[i];
        }
    }

    [NodeOverload("Core.Add")]
    public class TestAddArraysNodeExecution : DSP_Array_Node
    {
        public ValueInput<float> A;
        [ExecutionInput]
        public ValueInput<float> B;

        public readonly ValueOutput<float> Output;

        public override void Collect(DSP_BuildContext context, Span<bool> mask)
        {

        }

        public override void Process(DSP_Array_Context context)
        {
            var inputA = A.GetInputBuffer(context);
            var b = B.Evaluate(context.ExecutionContext);

            Console.WriteLine($"Adding {b} to array " + this.GetHashCode());

            var output = Output.GetOutputBufferOrReuse(context);

            for (int i = 0; i < output.Length; i++)
                output[i] = inputA[i] + b;
        }
    }
}
