using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ScopeNode
    {
        public ScopeNode Parent { get; private set; }
        public IExecutionRuntime Runtime { get; private set; }
        public bool IsRoot => Parent == null;

        public int NestedScopeCount => nestedScopes?.Count ?? 0;

        public int ValuesStoresOffset { get; private set; }
        public int ObjectsStoreOffset { get; private set; }


        ConcurrentDictionary<IExecutionRuntime, ScopeNode> nestedScopes;

        public ScopeNode()
        {
            // Root scope, has no offsetse or parents
        }

        public ScopeNode(ScopeNode parent, IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            this.Parent = parent;
            this.Runtime = runtime;
            this.ValuesStoresOffset = valuesStoreOffset;
            this.ObjectsStoreOffset = objectsStoreOffset;
        }

        public ScopeNode GetNestedScope(IExecutionRuntime runtime)
        {
            if (nestedScopes == null)
                return null;

            if (nestedScopes.TryGetValue(runtime, out var scope))
                return scope;

            return null;
        }

        public ScopeNode AllocateScope(IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            if (nestedScopes == null)
                nestedScopes = new ConcurrentDictionary<IExecutionRuntime, ScopeNode>();

            var scope = new ScopeNode(this, runtime, valuesStoreOffset, objectsStoreOffset);

            if (!nestedScopes.TryAdd(runtime, scope))
                throw new InvalidOperationException("Nested scope for given runtime already exists! This indicates a potential race condition.");

            return scope;
        }
    }
}
