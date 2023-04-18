using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct InputExecutionMetadata
    {
        public readonly short size;
        public readonly short stackOffset;
        public InputExecutionMetadata(short size, short stackOffset)
        {
            this.size = size;
            this.stackOffset = stackOffset;
        }
    }
}
