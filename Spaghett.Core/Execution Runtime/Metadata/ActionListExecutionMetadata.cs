using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Runtimes.Execution
{
    public readonly struct ActionListExecutionMetadata
    {
        public readonly MethodInfo Method;

        public ActionListExecutionMetadata(MethodInfo method)
        {
            this.Method = method;
        }
    }
}
