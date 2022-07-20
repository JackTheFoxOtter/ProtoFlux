using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ImpulseExport : IAction
    {
        public Node OwnerNode => null;
        public NodeRuntime Runtime { get; private set; }
        public int Index { get; private set; }

        public ImpulseExport(NodeRuntime runtime, int index)
        {
            this.Runtime = runtime;
            this.Index = index;
        }
    }
}
