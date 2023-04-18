using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct ScopeKey : IEquatable<ScopeKey>
    {
        public readonly IExecutionRuntime runtime;
        public readonly IExecutionNestedNode nestedNode;

        public ScopeKey(IExecutionRuntime runtime, IExecutionNestedNode nestedNode = null)
        {
            this.runtime = runtime;
            this.nestedNode = nestedNode;
        }

        public bool Equals(ScopeKey other) => runtime == other.runtime && nestedNode == other.nestedNode;

        public override bool Equals(object obj)
        {
            if (obj is ScopeKey other)
                return Equals(other);

            return false;
        }

        public override int GetHashCode() => HashCode.Combine(runtime, nestedNode);

        public static bool operator ==(ScopeKey left, ScopeKey right) => left.Equals(right);
        public static bool operator !=(ScopeKey left, ScopeKey right) => !(left == right);
    }
}
