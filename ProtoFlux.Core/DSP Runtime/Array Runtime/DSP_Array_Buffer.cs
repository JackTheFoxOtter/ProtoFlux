using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public abstract class DSP_Array_Buffer : DSP_Buffer
    {
        public abstract DSP_Array_Buffer Clone(DSP_Array_Context context, DSP_Array_Buffer source);
        public abstract void Copy(DSP_Array_Buffer source);
    }


    public class DSP_Array_Buffer<T> : DSP_Array_Buffer
        where T : struct
    {
        public override Type BufferType => typeof(T);

        public T[] Buffer { get; private set; }

        public DSP_Array_Buffer(int size)
        {
            Buffer = new T[size];
        }

        public override void Copy(DSP_Array_Buffer source)
        {
            var typedSource = (DSP_Array_Buffer<T>)source;
            System.Array.Copy(typedSource.Buffer, Buffer, Buffer.Length);
        }

        public override DSP_Array_Buffer Clone(DSP_Array_Context context, DSP_Array_Buffer source)
        {
            var newBuffer = context.AllocateBuffer<T>();
            newBuffer.Copy(source);
            return newBuffer;
        }

        public override void Recycle()
        {
            
        }
    }
}
