using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ScopePoint
    {
        public ScopePoint Parent { get; private set; }
        public IExecutionRuntime Runtime { get; private set; }
        public bool IsRoot => Parent == null;

        public int NestedScopeCount => nestedScopes?.Count ?? 0;

        public int ValuesStoresOffset { get; private set; }
        public int ObjectsStoreOffset { get; private set; }


        ConcurrentDictionary<IExecutionRuntime, ScopePoint> nestedScopes;

        public ScopePoint()
        {
            // Root scope, has no offsetse or parents
        }

        public ScopePoint(ScopePoint parent, IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            this.Parent = parent;
            this.Runtime = runtime;
            this.ValuesStoresOffset = valuesStoreOffset;
            this.ObjectsStoreOffset = objectsStoreOffset;
        }

        public ScopePoint GetNestedScope(IExecutionRuntime runtime)
        {
            if (nestedScopes == null)
                return null;

            if (nestedScopes.TryGetValue(runtime, out var scope))
                return scope;

            return null;
        }

        public ScopePoint AllocateScope(IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            if (nestedScopes == null)
                nestedScopes = new ConcurrentDictionary<IExecutionRuntime, ScopePoint>();

            var scope = new ScopePoint(this, runtime, valuesStoreOffset, objectsStoreOffset);

            if (!nestedScopes.TryAdd(runtime, scope))
                throw new InvalidOperationException("Nested scope for given runtime already exists! This indicates a potential race condition.");

            return scope;
        }
    }
}
