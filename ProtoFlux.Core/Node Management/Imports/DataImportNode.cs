using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    /// <summary>
    /// This is a special marker node for data imports into a given node group.
    /// It's necessary so the input source can determine which runtime the source belongs to.
    /// </summary>
    public class DataImportNode : Node
    {
    }
}
