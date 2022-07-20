using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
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
