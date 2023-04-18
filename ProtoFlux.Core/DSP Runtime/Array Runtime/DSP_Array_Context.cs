using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public class DSP_Array_Context : DSP_Context<DSP_Array_Buffer, DSP_Array_Context>
    {
        public DSP_Array_Buffer<T> AllocateBuffer<T>()
            where T : struct
        {
            var buffer = new DSP_Array_Buffer<T>(16);

            Console.WriteLine("Buffer allocated " + buffer.GetHashCode() + "\tThread: " + System.Threading.Thread.CurrentThread.ManagedThreadId);

            return buffer;
        }

        public override DSP_Array_Buffer CloneBuffer(DSP_Array_Buffer buffer)
        {
            Console.WriteLine("Cloning buffer " + buffer.GetHashCode() + "\tThread: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
            return buffer.Clone(this, buffer);
        }

        protected override DSP_Array_Context CloneSelf()
        {
            // TODO!!! Actual cloning
            var context = new DSP_Array_Context();

            Console.WriteLine("Context cloned " + context.GetHashCode() + "\tThread: " + System.Threading.Thread.CurrentThread.ManagedThreadId);

            return context;
        }

        public override void EnqueueTask(Action<DSP_Array_Context> task)
        {
            Task.Run(()=>task(this));
            //task(this);
        }

        public override void RecycleContext()
        {
            base.RecycleContext();
            Console.WriteLine("Context recycled " + GetHashCode() + "\tThread: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
        }

        protected override void RecycleBuffer(DSP_Array_Buffer buffer)
        {
            Console.WriteLine("Buffer recycled " + buffer.GetHashCode() + "\tThread: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
        }
    }

    public static class DSP_Array_BufferExtensions
    {
        public static T[] GetInputBuffer<T>(this ValueInput<T> input, DSP_Array_Context context)
            where T : unmanaged => throw new NotImplementedException();

        public static T[] GetOutputBuffer<T>(this ValueOutput<T> input, DSP_Array_Context context)
            where T : unmanaged => throw new NotImplementedException();

        public static T[] GetOutputBufferOrReuse<T>(this ValueOutput<T> input, DSP_Array_Context context)
            where T : unmanaged => throw new NotImplementedException();

        public static T[] GetInputBuffer<T>(this int index, DSP_Array_Context context)
            where T : unmanaged
        {
            return (context.TryGetInputBuffer(index) as DSP_Array_Buffer<T>)?.Buffer;
        }

        public static T[] GetOutputBuffer<T>(this int index, DSP_Array_Context context) where T : unmanaged
            => GetOutputBuffer<T>(index, context, false);
        public static T[] GetOutputBufferOrReuse<T>(this int index, DSP_Array_Context context) where T : unmanaged
            => GetOutputBuffer<T>(index, context, true);

        static T[] GetOutputBuffer<T>(int index, DSP_Array_Context context, bool allowReuse)
            where T : unmanaged
        {
            var buffer = (allowReuse ? context.TryGetOutputBufferOrReuseInput(index, b => b.BufferType == typeof(T))
                : context.TryGetOutputBuffer(index)) as DSP_Array_Buffer<T>;

            var outputBuffer = buffer?.Buffer;

            if(outputBuffer == null)
            {
                buffer = context.AllocateBuffer<T>();
                context.SetOutputBuffer(index, buffer);

                outputBuffer = buffer.Buffer;
            }

            return outputBuffer;
        }
    }
}
