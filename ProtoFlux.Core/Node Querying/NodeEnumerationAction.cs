using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public delegate void NodeEnumerationAction<T>(T node, NodeEnumerationContext context)
        where T : INode;
}
