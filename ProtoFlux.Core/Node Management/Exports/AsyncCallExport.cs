using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class AsyncCallExport : ImpulseExport, IAsyncOperation
    {
        public AsyncCallExport(ImpulseExportNode node, int index) : base(node, index)
        {
        }
    }
}
