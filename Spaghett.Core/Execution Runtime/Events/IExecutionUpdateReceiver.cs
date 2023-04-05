using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public interface IExecutionUpdateReceiver<C> : INode
        where C : ExecutionContext
    {
        void Update(C context);
    }
}
