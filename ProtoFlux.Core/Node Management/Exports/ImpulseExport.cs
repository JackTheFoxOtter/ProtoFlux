using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class ImpulseExport : IOperation
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }

        public ImpulseExport(ImpulseExportNode node, int index)
        {
            this.OwnerNode = node;
            this.Index = index;
        }
    }
}
