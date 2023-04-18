using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Reflection;

namespace ProtoFlux.Runtimes.Execution
{
    public static class ExecutionHelper
    {
        static ConcurrentDictionary<Type, int> _sizeCache = new ConcurrentDictionary<Type, int>();

        public static int SizeOf(Type type)
        {
            if (_sizeCache.TryGetValue(type, out var size))
                return size;

            try
            {
                var method = typeof(ExecutionHelper).GetMethod("SizeOfGeneric", BindingFlags.Static | BindingFlags.NonPublic);
                var generic = method.MakeGenericMethod(type);

                size = (int)generic.Invoke(null, null);

                _sizeCache.TryAdd(type, size);

                return size;
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception when determining size of type {type}", ex);
            }
        }

        static unsafe int SizeOfGeneric<T>() where T : unmanaged => sizeof(T);
    }
}
