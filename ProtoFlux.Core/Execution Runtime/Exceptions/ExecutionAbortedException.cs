using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public class ExecutionAbortedException : Exception
    {
        public IExecutionRuntime Runtime { get; private set; }
        public IOperation InitialOperation { get; private set; }
        public IOperation NextOperation { get; private set; }
        public bool IsAsyncContext { get; private set; }

        public ExecutionAbortedException(IExecutionRuntime runtime, IOperation initialOperation, IOperation nextOperation, bool isAsync) 
        {
            this.Runtime = runtime;
            this.InitialOperation = initialOperation;
            this.NextOperation = nextOperation;
            this.IsAsyncContext = isAsync;
        }
    }
}
