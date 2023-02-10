using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public abstract class GlobalRef
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }

        public GlobalRef(Node owner, int index)
        {
            this.OwnerNode = owner;
            this.Index = index;
        }
    }

    public class GlobalRef<T> : GlobalRef
    {
        Global<T> _global;

        public GlobalRef(Node owner, int index) : base(owner, index)
        {
        }

        public Global<T> Global
        {
            get => _global;
            set
            {
                if (OwnerNode.Runtime != value.Runtime)
                    throw new InvalidOperationException("GlobalRef can only target globals present in the same runtime");

                _global = value;
            }
        }
    }
}
