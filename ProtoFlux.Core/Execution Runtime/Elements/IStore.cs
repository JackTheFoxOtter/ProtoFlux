using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IStore
    {
    }

    public interface IStore<T> : IStore
    {
        T Read(ExecutionContext context);
        void Write(T value, ExecutionContext context);
    }

    public static class StoreHelpers
    {
        public static void Clear<T>(this IStore<T> store, ExecutionContext context) => store.Write(default, context);
    }
}
