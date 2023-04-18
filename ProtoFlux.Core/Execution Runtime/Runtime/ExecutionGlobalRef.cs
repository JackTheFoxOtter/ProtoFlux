using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public delegate void ExecutionGlobalRefHandler<in C, T>(T value, C context) where C : ExecutionContext;
    public delegate void ExecutionGlobalRefListHandler<in C, T>(int index, T value, C context) where C : ExecutionContext;
}
