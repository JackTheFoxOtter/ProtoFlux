using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct GlobalRefListExecutionMetadata
    {
        public readonly MethodInfo Method;

        public GlobalRefListExecutionMetadata(MethodInfo method)
        {
            this.Method = method;
        }
    }
}
