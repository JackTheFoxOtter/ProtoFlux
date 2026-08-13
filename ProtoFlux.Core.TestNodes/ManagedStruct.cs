using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    /// <summary>
    /// This struct specifically does not satisfy the unmanaged constraint
    /// </summary>
    public struct ManagedStruct
    {
        public int Value;
        public List<int> Object;
    }
}
