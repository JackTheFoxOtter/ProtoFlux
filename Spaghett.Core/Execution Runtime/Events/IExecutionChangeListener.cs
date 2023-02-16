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
    public interface IExecutionChangeListener<C>
        where C : ExecutionContext
    {
        void Changed(C context);
    }
}
