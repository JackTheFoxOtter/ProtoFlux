using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class Operation : ISyncOperation
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }

        public Operation(Node owner, int index)
        {
            this.OwnerNode = owner;
            this.Index = index;
        }

        public override string ToString() => $"Operation [{Index}] {OwnerNode?.GetOperationName(Index)} on {OwnerNode}";
    }
}
