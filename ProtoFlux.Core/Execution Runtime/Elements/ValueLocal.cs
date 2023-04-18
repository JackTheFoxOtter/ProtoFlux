using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public struct ValueLocal<T>
        where T : unmanaged
    {
        internal int offset;

        public T Read(ExecutionContext context) => context.Values.Read<T>(offset);
        public void Write(T value, ExecutionContext context) => context.Values.Write<T>(offset, value);
        public ref T Access(ExecutionContext context) => ref context.Values.Access<T>(offset);
    }
}
