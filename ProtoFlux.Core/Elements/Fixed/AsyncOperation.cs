using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class AsyncOperation : IAsyncOperation
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }
        public AsyncOperation(Node owner, int index)
        {
            this.OwnerNode = owner;
            this.Index = index;
        }

        public override string ToString() => $"AsyncOperation [{Index}] {OwnerNode?.GetOperation(Index)} on {OwnerNode}";
    }
}
