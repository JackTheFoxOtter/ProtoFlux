using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ContinuationExport : IOperation
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }

        public ContinuationExport(ImpulseExportNode node, int index)
        {
            this.OwnerNode = node;
            this.Index = index;
        }
    }
}
