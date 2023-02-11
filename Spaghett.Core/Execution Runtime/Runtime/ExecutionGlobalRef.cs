using Spaghett.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public delegate void ExecutionGlobalRefHandler<in C, T>(T oldValue, T newValue, C context) where C : ExecutionContext;
    public delegate void ExecutionGlobalRefListHandler<in C, T>(int index, T oldValue, T newValue, C context) where C : ExecutionContext;
}
