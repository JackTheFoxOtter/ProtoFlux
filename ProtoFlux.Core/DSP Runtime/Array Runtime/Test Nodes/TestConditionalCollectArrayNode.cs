using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public class TestConditionalCollectArrayNode : DSP_Array_Node
    {
        public ValueInput<float> OnTrue;
        public ValueInput<float> OnFalse;

        [ExecutionInput]
        public ValueInput<bool> Condition;

        public readonly ValueOutput<float> Output;

        public override void Collect(DSP_BuildContext context, Span<bool> mask)
        {
            var condition = Condition.Evaluate(context.ExecutionContext);

            Console.WriteLine("Collecting Conditional DSP: " + condition);

            if (condition)
                OnTrue.Collect(mask);
            else
                OnFalse.Collect(mask);
        }

        public override void Process(DSP_Array_Context context)
        {
            var sourceBuffer = OnTrue.GetInputBuffer(context) ?? OnFalse.GetInputBuffer(context);
            var outputBuffer = Output.GetOutputBufferOrReuse(context);

            // nothing further to be done
            if (sourceBuffer == outputBuffer)
                return;

            // they're different, must copy
            System.Array.Copy(sourceBuffer, outputBuffer, sourceBuffer.Length);
        }
    }
}
