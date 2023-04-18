using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public struct ObjectLocal<T>
    {
        internal int offset;

        public T Read(ExecutionContext context) => context.Objects.Read<T>(offset);
        public void Write(T value, ExecutionContext context) => context.Objects.Write(offset, value);
    }
}
