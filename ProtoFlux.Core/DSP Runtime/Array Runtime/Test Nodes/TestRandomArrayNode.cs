using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public class TestRandomArrayNode : DSP_Array_Node
    {
        public readonly ValueOutput<float> Output;

        public override void Collect(DSP_BuildContext context, Span<bool> mask)
        {
            
        }

        public override void Process(DSP_Array_Context context)
        {
            Console.WriteLine("Generating random array " + this.GetHashCode());

            var buffer = Output.GetOutputBufferOrReuse(context);
            var r = new Random();

            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = (float)r.NextDouble();
        }
    }
}
