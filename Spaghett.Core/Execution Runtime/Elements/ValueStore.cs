using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct ValueStore<T> : IStore<T>
        where T : unmanaged
    {
        public int Offset => offset;

        internal int offset;

        public T Read(ExecutionContext context) => context.ReadStoredValue<T>(offset);
        public void Write(T value, ExecutionContext context) => context.WriteStoredValue<T>(offset, value);
        public ref T Access(ExecutionContext context) => ref context.AccessStoredValue<T>(offset);
    }
}
