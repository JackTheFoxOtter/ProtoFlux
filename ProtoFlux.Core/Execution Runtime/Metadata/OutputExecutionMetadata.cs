using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct OutputExecutionMetadata
    {
        public readonly short size;

        public OutputExecutionMetadata(short size)
        {
            this.size = size;
        }
    }
}
