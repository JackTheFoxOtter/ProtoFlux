using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ContinuationExport : ImpulseExport
    {
        public ContinuationExport(ImpulseExportNode node, int index) : base(node, index)
        {
        }
    }
}
