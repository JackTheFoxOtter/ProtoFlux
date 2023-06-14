using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    internal abstract class ExecutionControlNode<C> : IExecutionNode<C>
        where C : ExecutionContext
    {
        public int FixedValueStackSize => throw new NotSupportedException();

        public int FixedObjectStackSize => throw new NotSupportedException();

        public int InputCount => throw new NotSupportedException();

        public int OutputCount => throw new NotSupportedException();

        public int FixedInputCount => throw new NotImplementedException();

        public int FixedOutputCount => throw new NotImplementedException();

        public int DynamicInputCount => throw new NotImplementedException();

        public int DynamicOutputCount => throw new NotImplementedException();

        public int FixedImpulseCount => throw new NotImplementedException();

        public int FixedOperationCount => throw new NotImplementedException();

        public int ImpulseCount => throw new NotImplementedException();

        public int OperationCount => throw new NotImplementedException();

        public int DynamicImpulseCount => throw new NotImplementedException();

        public int DynamicOperationCount => throw new NotImplementedException();

        public string Overload => throw new NotImplementedException();

        public bool IsPassthrough => throw new NotImplementedException();

        public NodeMetadata Metadata => throw new NotImplementedException();

        public bool CanBeEvaluated => throw new NotImplementedException();

        public int FixedLocalsCount => throw new NotImplementedException();

        public int FixedValueLocalsSize => throw new NotImplementedException();

        public int FixedObjectLocalsSize => throw new NotImplementedException();

        public int FixedReferenceCount => throw new NotImplementedException();

        public NodeRuntime Runtime => throw new NotImplementedException();

        public bool ListensToChanges => throw new NotImplementedException();

        public int FixedStoresCount => throw new NotImplementedException();

        public int FixedValueStoresSize => throw new NotImplementedException();

        public int FixedObjectStoresSize => throw new NotImplementedException();

        public bool HasSingleContinuation => throw new NotImplementedException();

        public bool HasSyncAsyncTransition => throw new NotImplementedException();

        public int IndexInGroup { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int FixedGlobalRefCount => throw new NotImplementedException();

        public int ArgumentCount => throw new NotImplementedException();

        public int AllocationIndex => throw new NotImplementedException();

        public int ValueStoreStartOffset { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int ObjectStoreStartOffset { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public abstract void Evaluate(C context);

        public IOperation GetOperation(int index)
        {
            throw new NotImplementedException();
        }

        public ExecutionOperationHandler<T> GetOperationHandler<T>(int index) where T : ExecutionContext
        {
            throw new NotImplementedException();
        }

        public short[] GetDefaultStackLayout()
        {
            throw new NotSupportedException();
        }

        public ExecutionOperationHandler<T> GetDynamicOperationHandler<T>(int listIndex, int index) where T : ExecutionContext
        {
            throw new NotImplementedException();
        }

        public IInputList GetInputList(int index)
        {
            throw new NotImplementedException();
        }

        public IOperation GetImpulseTarget(int index)
        {
            throw new NotImplementedException();
        }

        public object GetInputDefaultValue(int index)
        {
            throw new NotImplementedException();
        }

        public string GetInputName(int index)
        {
            throw new NotSupportedException();
        }

        public IOutput GetInputSource(int index)
        {
            throw new NotSupportedException();
        }

        public int GetInputStackOffset(int index)
        {
            throw new NotSupportedException();
        }

        public Type GetInputType(int index)
        {
            throw new NotSupportedException();
        }

        public DataClass GetInputTypeClass(int index)
        {
            throw new NotSupportedException();
        }

        public IOutput GetOutput(int index)
        {
            throw new NotSupportedException();
        }

        public string GetOutputName(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetOutputType(int index)
        {
            throw new NotSupportedException();
        }

        public DataClass GetOutputTypeClass(int index)
        {
            throw new NotSupportedException();
        }

        public int GetValueInputSize(int index)
        {
            throw new NotSupportedException();
        }

        public int GetValueOutputSize(int index)
        {
            throw new NotSupportedException();
        }

        public bool IsImpulseImplicit(int index)
        {
            throw new NotImplementedException();
        }

        public bool IsInputConditional(int index)
        {
            throw new NotImplementedException();
        }

        public bool IsOutputImplicit(int index)
        {
            throw new NotImplementedException();
        }

        public void SetInputSource(int index, IOutput source)
        {
            throw new NotImplementedException();
        }

        public IOutputList GetOutputList(int index)
        {
            throw new NotImplementedException();
        }

        public void SetImpulseTarget(int index, IOperation target)
        {
            throw new NotImplementedException();
        }

        public IImpulseList GetImpulseList(int index)
        {
            throw new NotImplementedException();
        }

        public SyncOperationList GetOperationList(int index)
        {
            throw new NotImplementedException();
        }

        public string GetInputListName(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetInputListTypeConstraint(int index)
        {
            throw new NotImplementedException();
        }

        public string GetOutputListName(int index)
        {
            throw new NotImplementedException();
        }

        public string GetOperationListName(int index)
        {
            throw new NotImplementedException();
        }

        public void CopyDynamicOutputLayout(INode source)
        {
            throw new NotImplementedException();
        }

        public void CopyDynamicOperationLayout(INode source)
        {
            throw new NotImplementedException();
        }

        public DataClass GetLocalDataClass(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetLocalType(int index)
        {
            throw new NotImplementedException();
        }

        public int GetValueLocalSize(int index)
        {
            throw new NotImplementedException();
        }

        public void SetLocalOffset(int index, int offset)
        {
            throw new NotImplementedException();
        }

        public string GetImpulseListName(int index)
        {
            throw new NotImplementedException();
        }

        public string GetReferenceName(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetReferenceType(int index)
        {
            throw new NotImplementedException();
        }

        public INode GetReferenceTarget(int index)
        {
            throw new NotImplementedException();
        }

        public void SetReferenceTarget(int index, INode target)
        {
            throw new NotImplementedException();
        }

        public bool TrySetReferenceTarget(int index, INode target)
        {
            throw new NotImplementedException();
        }

        public void SetInputSource(ElementRef input, IOutput source)
        {
            throw new NotImplementedException();
        }

        public void Initialize(NodeRuntime runtime, int allocationIndex)
        {
            throw new NotImplementedException();
        }

        public bool IsInputListeningToChanges(int index)
        {
            throw new NotImplementedException();
        }

        public CrossRuntimeInputAttribute GetInputCrossRuntime(int index)
        {
            throw new NotImplementedException();
        }

        public OutputChangeSource GetOutputChangeType(int index)
        {
            throw new NotImplementedException();
        }

        public DataClass GetStoreDataClass(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetStoreType(int index)
        {
            throw new NotImplementedException();
        }

        public int GetValueStoreSize(int index)
        {
            throw new NotImplementedException();
        }

        public void SetStoreOffset(int index, int offset)
        {
            throw new NotImplementedException();
        }

        public string GetImpulseName(int index)
        {
            throw new NotImplementedException();
        }

        public ImpulseType GetImpulseType(int index)
        {
            throw new NotImplementedException();
        }

        public bool IsOperationAsync(int index)
        {
            throw new NotImplementedException();
        }

        public bool IsOperationListAsync(int index)
        {
            throw new NotImplementedException();
        }

        public AsyncExecutionOperationHandler<T> GetAsyncOperationHandler<T>(int index) where T : ExecutionContext
        {
            throw new NotImplementedException();
        }

        public AsyncExecutionOperationHandler<T> GetDynamicAsyncOperationHandler<T>(int listIndex, int index) where T : ExecutionContext
        {
            throw new NotImplementedException();
        }

        IOperationList INode.GetOperationList(int index)
        {
            throw new NotImplementedException();
        }

        public string GetGlobalRefName(int index)
        {
            throw new NotImplementedException();
        }

        public Type GetGlobalRefValueType(int index)
        {
            throw new NotImplementedException();
        }

        public Global GetGlobalRefBinding(int index)
        {
            throw new NotImplementedException();
        }

        public void SetGlobalRefBinding(int index, Global binding)
        {
            throw new NotImplementedException();
        }

        public bool TrySetGlobalRefBinding(int index, Global binding)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public void GlobalChanged<T>(int index, T newValue, C context)
        {
            throw new NotImplementedException();
        }

        public void ListGlobalChanged<T>(int listIndex, int index, T newValue, C context)
        {
            throw new NotImplementedException();
        }

        public bool CanOperationContinueTo(int index, string impulseName)
        {
            throw new NotImplementedException();
        }

        public bool CanOperationListContinueTo(int index, string impulseName)
        {
            throw new NotImplementedException();
        }

        public bool OperationHasSingleContinuation(int index)
        {
            throw new NotImplementedException();
        }

        public bool OperationHasSyncAsyncTransition(int index)
        {
            throw new NotImplementedException();
        }

        public string GetOperationName(int index)
        {
            throw new NotImplementedException();
        }

        public bool IsOperationPassthrough(int index)
        {
            throw new NotImplementedException();
        }
    }
}
