using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public interface IExecutionNode : INode
    {
        bool CanBeEvaluated { get; }

        int FixedValueStackSize { get; }
        int FixedObjectStackSize { get; }

        int FixedLocalsCount { get; }
        int FixedValueLocalsSize { get; }
        int FixedObjectLocalsSize { get; }

        int FixedStoresCount { get; }
        int FixedValueStoresSize { get; }
        int FixedObjectStoresSize { get; }

        int ValueStoreStartOffset { get; set; }
        int ObjectStoreStartOffset { get; set; }

        int GetValueInputSize(int index);
        int GetInputStackOffset(int index);
        short[] GetDefaultStackLayout();
        int GetValueOutputSize(int index);
        bool IsOperationPassThrough(int index);
        ExecutionOperationHandler<T> GetOperationHandler<T>(int index) where T : ExecutionContext;
        ExecutionOperationHandler<T> GetDynamicOperationHandler<T>(int listIndex, int index) where T : ExecutionContext;
        AsyncExecutionOperationHandler<T> GetAsyncOperationHandler<T>(int index) where T : ExecutionContext;
        AsyncExecutionOperationHandler<T> GetDynamicAsyncOperationHandler<T>(int listIndex, int index) where T : ExecutionContext;

        DataClass GetLocalDataClass(int index);
        Type GetLocalType(int index);
        int GetValueLocalSize(int index);
        void SetLocalOffset(int index, int offset);


        DataClass GetStoreDataClass(int index);
        Type GetStoreType(int index);
        int GetValueStoreSize(int index);
        void SetStoreOffset(int index, int offset);
    }

    public interface IExecutionNode<in C> : IExecutionNode
        where C : ExecutionContext
    {
        void Evaluate(C context);

        void GlobalChanged<T>(int index, T value, C context);
        void ListGlobalChanged<T>(int listIndex, int index, T value, C context);
    }
}
