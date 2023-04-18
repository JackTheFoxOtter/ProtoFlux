using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct OperationListExecutionMetadata
    {
        public readonly MethodInfo SyncMethod;
        public readonly MethodInfo AsyncMethod;

        public OperationListExecutionMetadata(MethodInfo syncMethod, MethodInfo asyncMethod)
        {
            this.SyncMethod = syncMethod;
            this.AsyncMethod = asyncMethod;
        }
    }
}
