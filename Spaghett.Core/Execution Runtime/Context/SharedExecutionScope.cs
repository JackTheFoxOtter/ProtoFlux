using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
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

            ValuesStore = new byte[1024 * 4]; // 4 kB? Just eyeballed this, will probably make this dynamically expandable later, but might need a limit
            ObjectsStore = new object[1024];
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
                    throw new OverflowException("ValueStore overflow");

                if (_allocatedObjectStoreSize > ObjectsStore.Length)
                    throw new OverflowException("ObjectStore overflow");

                return nestedScope;
            }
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
