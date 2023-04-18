using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class GlobalRef : IGlobalRef
    {
        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }

        public abstract Global UntypedGlobal { get; }
        public abstract void ClearReference();

        public GlobalRef(Node owner, int index)
        {
            this.OwnerNode = owner;
            this.Index = index;
        }
    }

    public class GlobalRef<T> : GlobalRef, IGlobalRef<T>
    {
        Global<T> _global;

        public GlobalRef(Node owner, int index) : base(owner, index)
        {
        }

        public override Global UntypedGlobal => Global;

        public Global<T> Global
        {
            get => _global;
            set
            {
                if (value != null && OwnerNode.Runtime != value.Runtime)
                    throw new InvalidOperationException("GlobalRef can only target globals present in the same runtime");

                // Unregister any existing listener
                _global?.UnregisterListener(this);

                // Assign and register new listener
                _global = value;
                _global?.RegisterListener(this);
            }
        }

        public override void ClearReference()
        {
            if (_global != null)
                Global = null;
        }
    }

    public static class GlobalRefHelper
    {
        public static T Read<T>(this GlobalRef<T> global, ExecutionContext context) => context.CurrentScope.ReadGlobal<T>(global);
        public static bool Write<T>(this GlobalRef<T> global, T value, ExecutionContext context) => context.CurrentScope.WriteGlobal<T>(global, value);
    }
}
