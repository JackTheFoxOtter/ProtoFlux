using Spaghett.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public class ImpulseExportWrapper<C>
        where C : ExecutionContext
    {
        public int Index { get; private set; }
        public bool IsLast { get; internal set; }

        public ImpulseExportWrapper(int index)
        {
            this.Index = index;
        }

        public ISyncOperation Execute(C context)
        {
            // If the impulse export is the very last thing to be executed within given frame, then handle them
            // as exports, which will avoid recursive calls and keeping stack frames for longer than necessary
            if (IsLast && context.CurrentFramePins == 1)
                context.ImpulseExport = Index;
            else
                context.InvokeImpulseExport(Index);

            // We cannot have any in-context continuations
            return null;
        }
    }
}
