using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using System.Runtime.InteropServices.WindowsRuntime;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct NodeStoreOffsets
    {
        public readonly int valuesOffset;
        public readonly int objectsOffset;

        public NodeStoreOffsets(int valuesOffset, int objectsOffset)
        {
            this.valuesOffset = valuesOffset;
            this.objectsOffset = objectsOffset;
        }
    }

    public class ScopePoint
    {
        public ScopePoint Parent { get; private set; }
        public ScopeKey Key { get; private set; }
        public IExecutionRuntime Runtime => Key.runtime;
        public IExecutionNestedNode NestedNode => Key.nestedNode;
        public bool IsRoot => Parent == null;
        public int Depth { get; private set; }

        public int NestedScopeCount => nestedScopes?.Count ?? 0;

        public int ValuesStoreOffset { get; private set; }
        public int ObjectsStoreOffset { get; private set; }

        /// <summary>
        /// Indicates if the globals are mapped in the current scope point. There is a possibility that globals won't be mapped
        /// at certain scope points, because of recursion - at any given depth they will only be mapped once.
        /// </summary>
        public bool AreGlobalsMapped => _mappedGlobals != null;

        IGlobalValue[] _mappedGlobals;

        ConcurrentDictionary<ScopeKey, ScopePoint> nestedScopes;

        Dictionary<IExecutionNode, NodeStoreOffsets> explicitNodeMap;

        public ScopePoint()
        {
            // Root scope, has no offsetse or parents
        }

        public ScopePoint(ScopePoint parent, in ScopeKey key, int valuesStoreOffset, int objectsStoreOffset)
        {
            this.Parent = parent;
            this.Key = key;
            this.ValuesStoreOffset = valuesStoreOffset;
            this.ObjectsStoreOffset = objectsStoreOffset;
            this.Depth = parent.Depth + 1;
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

        public bool WriteGlobal<T>(GlobalRef<T> globalRef, T value)
        {
            if (globalRef.Global == null)
                return false;

            return WriteGlobal<T>(globalRef.Global.Index, value);
        }

        public bool WriteGlobal<T>(int index, T value)
        {
            if (_mappedGlobals == null)
                return false;

            var global = _mappedGlobals[index];

            if (global == null)
                return false;

            var typedGlobal = (IGlobalValue<T>)global;

            return typedGlobal.SetValue(value);
        }

        public bool HasAnyStoreDataInHierarchy()
        {
            if (!IsRoot && (Runtime.ValueStoreSize > 0 || Runtime.ObjectStoreSize > 0))
                return true;

            if (nestedScopes != null)
            {
                foreach (var scope in nestedScopes)
                    if (scope.Value.HasAnyStoreDataInHierarchy())
                        return true;
            }

            return false;
        }

        public void ComputeTotalStoreSizes(out int valueStoreSize, out int objectStoreSize)
        {
            if (!IsRoot)
            {
                valueStoreSize = Runtime.ValueStoreSize;
                objectStoreSize = Runtime.ObjectStoreSize;
            }
            else
            {
                valueStoreSize = 0;
                objectStoreSize = 0;
            }

            if (nestedScopes == null)
                return;

            foreach(var point in nestedScopes)
            {
                point.Value.ComputeTotalStoreSizes(out var valueSize, out var objectSize);

                valueStoreSize += valueStoreSize;
                objectStoreSize += objectSize;
            }
        }

        internal void CaptureExplicitNodeMap()
        {
            if (!IsRoot)
            {
                explicitNodeMap = new Dictionary<IExecutionNode, NodeStoreOffsets>();

                foreach (var node in Runtime.Nodes)
                {
                    // Ignore nodes that have both value & object store offsets set to negative, because they haven't been built yet
                    if (node.FixedStoresCount > 0 && (node.ValueStoreStartOffset >= 0 || node.ObjectStoreStartOffset >= 0))
                        explicitNodeMap.Add(node, new NodeStoreOffsets(node.ValueStoreStartOffset, node.ObjectStoreStartOffset));
                }
            }

            if (nestedScopes != null)
                foreach (var scope in nestedScopes)
                    scope.Value.CaptureExplicitNodeMap();
        }

        internal NodeStoreOffsets? GetStoredOffset(IExecutionNode node)
        {
            if (explicitNodeMap.TryGetValue(node, out var offsets))
                return offsets;

            return null;
        }
    }
}
