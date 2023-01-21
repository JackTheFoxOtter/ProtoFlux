using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ScopeData
    {
        public ScopeData Parent { get; private set; }
        public IExecutionRuntime Runtime { get; private set; }
        public bool IsRoot => Parent == null;

        public int NestedScopeCount => nestedScopes?.Count ?? 0;

        public int ValuesStoresOffset { get; private set; }
        public int ObjectsStoreOffset { get; private set; }


        Dictionary<IExecutionRuntime, ScopeData> nestedScopes;

        public ScopeData()
        {
            // Root scope, has no offsetse or parents
        }

        public ScopeData(ScopeData parent, IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            this.Parent = parent;
            this.Runtime = runtime;
            this.ValuesStoresOffset = valuesStoreOffset;
            this.ObjectsStoreOffset = objectsStoreOffset;
        }

        public ScopeData GetNestedScope(IExecutionRuntime runtime)
        {
            if (nestedScopes == null)
                return null;

            if (nestedScopes.TryGetValue(runtime, out var scope))
                return scope;

            return null;
        }

        public ScopeData AllocateScope(IExecutionRuntime runtime, int valuesStoreOffset, int objectsStoreOffset)
        {
            if (nestedScopes == null)
                nestedScopes = new Dictionary<IExecutionRuntime, ScopeData>();

            var scope = new ScopeData(this, runtime, valuesStoreOffset, objectsStoreOffset);

            nestedScopes.Add(runtime, scope);

            return scope;
        }
    }
}
