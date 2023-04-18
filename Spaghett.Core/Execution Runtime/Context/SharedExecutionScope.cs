using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public class SharedExecutionScope
    {
        public ScopePoint RootScope { get; private set; }
        public byte[] ValuesStore { get; private set; }
        public object[] ObjectsStore { get; private set; }

        object _lock = new object();

        int _allocatedValueStoreSize;
        int _allocatedObjectStoreSize;

        public SharedExecutionScope()
        {
            RootScope = new ScopePoint();

            ValuesStore = new byte[4096 * 4]; // 16 kB? Just eyeballed this, will probably make this dynamically expandable later, but might need a limit
            ObjectsStore = new object[4096];
        }

        public ScopePoint GetNestedScopeOrAllocate(ScopePoint sourcePoint, IExecutionRuntime runtime, IExecutionNestedNode node)
        {
            var scopeKey = new ScopeKey(runtime, node);

            var nestedScope = sourcePoint.GetNestedScope(scopeKey);

            if (nestedScope != null)
                return nestedScope;

            // It's not allocated yet, we must allocate now!
            lock(_lock)
            {
                // try again, it's possible another thread has allocated it in the meanwhile
                nestedScope = sourcePoint.GetNestedScope(scopeKey);

                if (nestedScope != null)
                    return nestedScope;

                nestedScope = sourcePoint.AllocateScope(scopeKey, _allocatedValueStoreSize, _allocatedObjectStoreSize);

                _allocatedValueStoreSize += runtime.ValueStoreSize;
                _allocatedObjectStoreSize += runtime.ObjectStoreSize;

                if (_allocatedValueStoreSize > ValuesStore.Length)
                    throw new OverflowException($"ValueStore overflow. ValueStore.Length: {ValuesStore.Length}. AllocatedSize: {_allocatedValueStoreSize}. RuntimeSize: {runtime.ValueStoreSize}");

                if (_allocatedObjectStoreSize > ObjectsStore.Length)
                    throw new OverflowException($"ObjectStore overflow. ObjectStore.Length: {ObjectsStore.Length}. AllocatedSize: {_allocatedObjectStoreSize}. RuntimeSize: {runtime.ObjectStoreSize}");

                return nestedScope;
            }
        }

        public bool HasAnyStoreDataInHierarchy() => RootScope.HasAnyStoreDataInHierarchy();

        public void ComputeTotalStoreSizes(out int valueStoreSize, out int objectStoreSize) => RootScope.ComputeTotalStoreSizes(out valueStoreSize, out objectStoreSize);

        public ScopePoint CaptureScopeAndSwap(ref byte[] valuesStore, ref object[] objectsStore)
        {
            if(valuesStore == null)
                throw new ArgumentNullException(nameof(valuesStore));

            if (objectsStore == null)
                throw new ArgumentNullException(nameof(objectsStore));

            if (valuesStore.Length != ValuesStore.Length)
                throw new ArgumentException("ValuesStore array must be the same length as existing one");

            if (objectsStore.Length != ObjectsStore.Length)
                throw new ArgumentException("ValuesStore array must be the same length as existing one");

            var currentRoot = RootScope;
            currentRoot.CaptureExplicitNodeMap();

            var currentValues = ValuesStore;
            var currentObjects = ObjectsStore;

            ValuesStore = valuesStore;
            ObjectsStore = objectsStore;

            valuesStore = currentValues;
            objectsStore = currentObjects;

            RootScope = new ScopePoint();

            _allocatedValueStoreSize = 0;
            _allocatedObjectStoreSize = 0;

            return currentRoot;
        }

        public void Clear()
        {
            RootScope = new ScopePoint();

            // Clear the arrays, so there's no garbage data
            Array.Clear(ValuesStore, 0, _allocatedValueStoreSize);
            Array.Clear(ObjectsStore, 0, _allocatedObjectStoreSize);

            _allocatedValueStoreSize = 0;
            _allocatedObjectStoreSize = 0;
        }
    }
}
