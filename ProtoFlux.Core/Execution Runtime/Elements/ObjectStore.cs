using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct ObjectStore<T> : IStore<T>
    {
        public int Offset => offset;

        internal int offset;

        public T Read(ExecutionContext context) => context.ReadStoredObject<T>(offset);
        public void Write(T value, ExecutionContext context) => context.WriteStoredObject(offset, value);
    }
}
