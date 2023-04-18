using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct GlobalRefExecutionMetadata
    {
        public readonly MethodInfo Method;

        public GlobalRefExecutionMetadata(MethodInfo method)
        {
            this.Method = method;
        }
    }
}
