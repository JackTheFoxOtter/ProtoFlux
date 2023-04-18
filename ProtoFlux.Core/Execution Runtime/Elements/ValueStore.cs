using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct ValueStore<T> : IStore<T>
        where T : unmanaged
    {
        public int Offset => offset;

        internal int offset;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T Read(ExecutionContext context) => context.ReadStoredValue<T>(offset);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(T value, ExecutionContext context) => context.WriteStoredValue<T>(offset, value);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref T Access(ExecutionContext context) => ref context.AccessStoredValue<T>(offset);
    }
}
