using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Runtimes.Execution
{
    public readonly struct ActionExecutionMetadata
    {
        public readonly MethodInfo Method;

        public ActionExecutionMetadata(MethodInfo method)
        {
            this.Method = method;
        }
    }
}
