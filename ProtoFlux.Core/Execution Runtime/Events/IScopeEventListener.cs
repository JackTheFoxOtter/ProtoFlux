using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public interface IScopeEventListener<in C>
    {
        void AddedToScope(C context);
        void RemovedFromScope(C context);
    }
}
