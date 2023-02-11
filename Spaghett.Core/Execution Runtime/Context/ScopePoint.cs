using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public class ScopePoint
    {
        public ScopePoint Parent { get; private set; }
        public ScopeKey Key { get; private set; }
        public bool IsRoot => Parent == null;

        public int NestedScopeCount => nestedScopes?.Count ?? 0;

        public int ValuesStoresOffset { get; private set; }
        public int ObjectsStoreOffset { get; private set; }

        /// <summary>
        /// Indicates if the globals are mapped in the current scope point. There is a possibility that globals won't be mapped
        /// at certain scope points, because of recursion - at any given depth they will only be mapped once.
        /// </summary>
        public bool AreGlobalsMapped => _mappedGlobals != null;

        IGlobalValue[] _mappedGlobals;


        ConcurrentDictionary<ScopeKey, ScopePoint> nestedScopes;

        public ScopePoint()
        {
            // Root scope, has no offsetse or parents
        }

        public ScopePoint(ScopePoint parent, in ScopeKey key, int valuesStoreOffset, int objectsStoreOffset)
        {
            this.Parent = parent;
            this.Key = key;
            this.ValuesStoresOffset = valuesStoreOffset;
            this.ObjectsStoreOffset = objectsStoreOffset;
        }

        public ScopePoint GetNestedScope(in ScopeKey key)
        {
            if (nestedScopes == null)
                return null;

            if (nestedScopes.TryGetValue(key, out var scope))
                return scope;

            return null;
        }

        public ScopePoint AllocateScope(ScopeKey key, int valuesStoreOffset, int objectsStoreOffset)
        {
            if (nestedScopes == null)
                nestedScopes = new ConcurrentDictionary<ScopeKey, ScopePoint>();

            var scope = new ScopePoint(this, key, valuesStoreOffset, objectsStoreOffset);

            if (!nestedScopes.TryAdd(key, scope))
                throw new InvalidOperationException("Nested scope for given runtime already exists! This indicates a potential race condition.");

            return scope;
        }

        internal void MapGlobals(IGlobalValue[] globals)
        {
            this._mappedGlobals = globals;
        }

        public T ReadGlobal<T>(GlobalRef<T> globalRef)
        {
            if (globalRef.Global == null)
                return default;

            return ReadGlobal<T>(globalRef.Global.Index);
        }

        public T ReadGlobal<T>(int index)
        {
            if (_mappedGlobals == null)
                return default;

            var global = _mappedGlobals[index];

            if (global == null)
                return default;

            var typedGlobal = (IGlobalValue<T>)global;

            return typedGlobal.Value;
        }
    }
}
