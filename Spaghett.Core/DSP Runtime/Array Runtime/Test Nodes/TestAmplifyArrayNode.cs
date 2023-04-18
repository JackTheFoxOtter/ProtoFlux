using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public class TestAmplifyArray : DSP_Array_Node
    {
        public ValueInput<float> Input;
        public readonly ValueOutput<float> Output;

        [ExecutionInput]
        public ValueInput<float> Multiplier;

        public override void Collect(DSP_BuildContext context, Span<bool> mask)
        {

        }

        public override void Process(DSP_Array_Context context)
        {
            var mul = Multiplier.Evaluate(context.ExecutionContext);

            Console.WriteLine($"Multiplying array by {mul}\t" + this.GetHashCode());

            var inputBuffer = Input.GetInputBuffer(context);

            if (inputBuffer != null)
            {
                var outputBuffer = Output.GetOutputBufferOrReuse(context);

                for (int i = 0; i < inputBuffer.Length; i++)
                    outputBuffer[i] = inputBuffer[i] * mul;
            }
        }
    }
}
