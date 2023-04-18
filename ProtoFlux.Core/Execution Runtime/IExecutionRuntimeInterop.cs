using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public interface IExecutionRuntimeInterop
    {
        // Indicates whether any input nodes for execution entry points must be local
        // This is necessary for certain runtimes, because they might need to pre-evaluate all those nodes
        // and then access the pre-evaluated data from the context (e.g. when multithreading is in play)
        bool InputNodesMustBeLocal { get; }
    }
}
