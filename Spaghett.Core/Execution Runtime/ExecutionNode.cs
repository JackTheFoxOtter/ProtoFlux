using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Reflection;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public abstract class ExecutionNode<C> : Node, IExecutionNode<C>
        where C : ExecutionContext
    {
        static ConcurrentDictionary<Type, ExecutionNodeMetadata> _metadataCache = new ConcurrentDictionary<Type, ExecutionNodeMetadata>();
        const BindingFlags ACTION_BIND_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags LOCALS_BIND_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags STORES_BIND_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        public abstract void Evaluate(C context);
        public abstract bool CanBeEvaluated { get; }


        public virtual int FixedValueStackSize => ExecutionMetadata.FixedValueStackSize;
        public virtual int FixedObjectStackSize => ExecutionMetadata.FixedObjectStackSize;

        public virtual int FixedLocalsCount => ExecutionMetadata.FixedLocalsCount;
        public virtual int FixedValueLocalsSize => ExecutionMetadata.FixedValueLocalsSize;
        public virtual int FixedObjectLocalsSize => ExecutionMetadata.FixedObjectLocalsSize;

        public virtual int FixedStoresCount => ExecutionMetadata.FixedStoresCount;
        public virtual int FixedValueStoresSize => ExecutionMetadata.FixedValueStoresSize;
        public virtual int FixedObjectStoresSize => ExecutionMetadata.FixedObjectStoresSize;


        public virtual int GetValueInputSize(int index)
        {
            var metadata = ExecutionMetadata;

            if(index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].size;

            // must determine the size dynamically
            var input = GetDynamicInputList(ref index, out _);

            var type = input.GetInputType(index);

            return ExecutionHelper.SizeOf(type);
        }

        public virtual int GetInputStackOffset(int index) => ExecutionMetadata.FixedInputs[index].stackOffset;
        public virtual short[] GetDefaultStackLayout() => ExecutionMetadata.DefaultFixedStackLayout;
        public virtual int GetValueOutputSize(int index)
        {
            var metadata = ExecutionMetadata;

            if(index < metadata.FixedOutputCount)
            {
                var outputMetadata = metadata.FixedOutputs[index];

                if (outputMetadata.size <= 0)
                    throw new InvalidOperationException($"Output with index {index} is not of value type");

                return outputMetadata.size;
            }

            var list = GetDynamicOutputList(ref index, out _);
            var type = list.GetOutputType(index);

            return ExecutionHelper.SizeOf(type);
        }

        public virtual ExecutionActionHandler<T> GetActionHandler<T>(int index)
            where T : ExecutionContext
        {
            var metadata = ExecutionMetadata;
            var action = metadata.FixedActions[index];

            MethodInfo method;

            if (action.Method == null)
            {
                // is self action
                method = GetType().GetMethod("Run");
            }
            else
                method = action.Method;

            var targetType = typeof(ExecutionActionHandler<T>);

            return (ExecutionActionHandler<T>)Delegate.CreateDelegate(targetType, this, method);
        }

        public virtual ExecutionActionHandler<T> GetDynamicActionHandler<T>(int listIndex, int index)
            where T : ExecutionContext
        {
            var metadata = ExecutionMetadata;
            var list = metadata.DynamicActions[listIndex];

            var targetType = typeof(ExecutionListActionHandler<T>);
            var target = (ExecutionListActionHandler<T>)Delegate.CreateDelegate(targetType, this, list.Method);
            var wrapper = new ExecutionListActionWrapper<T>(target, index);

            return wrapper.Execute;
        }

        public virtual DataClass GetLocalDataClass(int index) => ExecutionMetadata.FixedLocals[index].dataClass;
        public virtual Type GetLocalType(int index) => ExecutionMetadata.FixedLocals[index].type;
        public virtual int GetValueLocalSize(int index) => ExecutionMetadata.FixedLocals[index].valueSize;
        public virtual void SetLocalOffset(int index, int offset)
        {
            var field = ExecutionMetadata.FixedLocals[index].field;
            var offsetField = field.FieldType.GetField("offset", LOCALS_BIND_FLAGS);
            var value = field.GetValue(this);
            offsetField.SetValue(value, offset);
            field.SetValue(this, value);
        }

        public virtual DataClass GetStoreDataClass(int index) => ExecutionMetadata.FixedStores[index].dataClass;
        public virtual Type GetStoreType(int index) => ExecutionMetadata.FixedStores[index].type;
        public virtual int GetValueStoreSize(int index) => ExecutionMetadata.FixedStores[index].valueSize;
        public virtual void SetStoreOffset(int index, int offset)
        {
            var field = ExecutionMetadata.FixedStores[index].field;
            var offsetField = field.FieldType.GetField("offset", STORES_BIND_FLAGS);
            var value = field.GetValue(this);
            offsetField.SetValue(value, offset);
            field.SetValue(this, value);
        }

        public virtual ExecutionNodeMetadata ExecutionMetadata
        {
            get
            {
                var type = this.GetType();

                if (_metadataCache.TryGetValue(type, out var metadata))
                    return metadata;

                var baseMetadata = base.Metadata;

                // generate metadata using reflection
                metadata = new ExecutionNodeMetadata();

                foreach (var input in baseMetadata.FixedInputs)
                {
                    // conditional inputs do not affect the stack size
                    if (input.IsConditional)
                        continue;

                    switch (input.DataClass)
                    {
                        case DataClass.Value:
                            var size = ExecutionHelper.SizeOf(input.InputType);
                            metadata.FixedValueStackSize += size;
                            break;

                        case DataClass.Object:
                            metadata.FixedObjectStackSize++;
                            break;

                        default:
                            throw new NotImplementedException("Unsupported data class");
                    }
                }

                int valueStackOffset = -metadata.FixedValueStackSize;
                int objectStackOffset = -metadata.FixedObjectStackSize;

                foreach (var input in baseMetadata.FixedInputs)
                {
                    switch (input.DataClass)
                    {
                        case DataClass.Value:
                            var size = ExecutionHelper.SizeOf(input.InputType);

                            if (input.IsConditional)
                                metadata.FixedInputs.Add(new InputExecutionMetadata((short)size, -1));
                            else
                            {
                                metadata.FixedInputs.Add(new InputExecutionMetadata((short)size, (short)valueStackOffset));
                                valueStackOffset += size;
                            }
                            break;

                        case DataClass.Object:

                            if (input.IsConditional)
                                metadata.FixedInputs.Add(new InputExecutionMetadata(-1, -1));
                            else
                            {
                                metadata.FixedInputs.Add(new InputExecutionMetadata(-1, (short)objectStackOffset));
                                objectStackOffset++;
                            }
                            break;

                        default:
                            throw new NotImplementedException("Unsupported data class");
                    }
                }

                foreach (var output in baseMetadata.FixedOutputs)
                {
                    switch (output.DataClass)
                    {
                        case DataClass.Value:
                            metadata.FixedOutputs.Add(new OutputExecutionMetadata((short)ExecutionHelper.SizeOf(output.OutputType)));
                            break;

                        case DataClass.Object:
                            metadata.FixedOutputs.Add(new OutputExecutionMetadata(-1));
                            break;

                        default:
                            throw new NotImplementedException("Unsupported data class");
                    }
                }

                foreach (var action in baseMetadata.FixedActions)
                {
                    if (action.IsSelf)
                        metadata.FixedActions.Add(new ActionExecutionMetadata());
                    else
                    {
                        // find a method with the right name
                        var method = type.GetMethod("Do" + action.Name, ACTION_BIND_FLAGS);

                        if (method == null)
                            throw new Exception($"Matching method not found for acton {action.Name}");

                        // TODO!!! Validate signature?
                        metadata.FixedActions.Add(new ActionExecutionMetadata(method));
                    }
                }

                foreach (var actionList in baseMetadata.DynamicActions)
                {
                    var method = type.GetMethod("Do" + actionList.Name, ACTION_BIND_FLAGS);

                    if (method == null)
                        throw new Exception($"Matching method not found for action list {actionList.Name}");

                    metadata.DynamicActions.Add(new ActionListExecutionMetadata(method));
                }

                foreach (var field in type.EnumerateAllInstanceFields(t => !t.IsGenericType || t.GetGenericTypeDefinition() != typeof(ExecutionNode<>)))
                {
                    if (field.FieldType.IsGenericType)
                    {
                        var generic = field.FieldType.GetGenericTypeDefinition();

                        if (generic == typeof(ValueLocal<>))
                            metadata.FixedLocals.Add(new LocalExecutionMetadata(field, DataClass.Value));
                        else if (generic == typeof(ObjectLocal<>))
                            metadata.FixedLocals.Add(new LocalExecutionMetadata(field, DataClass.Object));
                        else if (generic == typeof(ValueStore<>))
                            metadata.FixedStores.Add(new StoreExecutionMetadata(field, DataClass.Value));
                        else if (generic == typeof(ObjectStore<>))
                            metadata.FixedStores.Add(new StoreExecutionMetadata(field, DataClass.Object));
                    }
                }

                foreach (var local in metadata.FixedLocals)
                {
                    if (local.valueSize > 0)
                        metadata.FixedValueLocalsSize += local.valueSize;
                    else
                        metadata.FixedObjectLocalsSize++;
                }

                foreach(var store in metadata.FixedStores)
                {
                    if (store.valueSize > 0)
                        metadata.FixedValueStoresSize += store.valueSize;
                    else
                        metadata.FixedObjectStoresSize++;
                }

                metadata.GenerateDefaultStackLayout();

                _metadataCache.TryAdd(type, metadata);

                return metadata;
            }
        }
    }

    public abstract class ValueFunctionNode<C, T> : ExecutionNode<C>, IValueOutput<T>
        where C : ExecutionContext
        where T : unmanaged
    {
        public Node OwnerNode => this;

        public override int OutputCount => 1;

        public Type OutputType => typeof(T);
        public DataClass OutputDataClass => DataClass.Value;

        public override bool CanBeEvaluated => true;

        public override IOutput GetOutput(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return this;
        }

        public override Type GetOutputType(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return typeof(T);
        }

        public override DataClass GetOutputTypeClass(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return DataClass.Value;
        }

        public override void Evaluate(C context)
        {
            var result = Compute(context);
            context.PopInputs();
            context.Values.Push(result);
        }

        protected abstract T Compute(C context);
    }

    public abstract class ObjectFunctionNode<C, T> : ExecutionNode<C>, IObjectOutput<T>
        where C : ExecutionContext
    {
        public Node OwnerNode => this;

        public override int OutputCount => 1;

        public Type OutputType => typeof(T);

        public DataClass OutputDataClass => DataClass.Object;

        public override bool CanBeEvaluated => true;

        public override IOutput GetOutput(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return this;
        }

        public override Type GetOutputType(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return typeof(T);
        }

        public override DataClass GetOutputTypeClass(int index)
        {
            if (index != 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            return DataClass.Object;
        }

        public override void Evaluate(C context)
        {
            var result = Compute(context);
            context.PopInputs();
            context.Objects.Push(result);
        }

        protected abstract T Compute(C context);
    }

    public abstract class VoidNode<C> : ExecutionNode<C>
        where C : ExecutionContext
    {
        public override bool CanBeEvaluated => true;

        public override void Evaluate(C context)
        {
            Compute(context);
            context.PopInputs();
        }

        protected virtual void Compute(C context) => throw new NotImplementedException();
    }

    public interface IExecutionActionNode : IAction
    {
        ExecutionActionHandler<C> GetHandler<C>() where C : ExecutionContext;
    }

    public abstract class ActionNode<C> : ExecutionNode<C>, IExecutionActionNode
        where C : ExecutionContext
    {
        public Node OwnerNode => this;
        public ExecutionActionHandler<C> Handler => Run;
        public override bool CanBeEvaluated => false;
        public override void Evaluate(C context) => throw new NotSupportedException("Evaluation is not supported for action nodes.");

        public ExecutionActionHandler<T> GetHandler<T>()
            where T : ExecutionContext
        {
            return (ExecutionActionHandler<T>)(ExecutionActionHandler<C>)Run;
        }

        public abstract void Run(C context);
    }

    public abstract class ActionFlowNode<C> : ActionNode<C>
        where C : ExecutionContext
    {
        [ImplicitImpulse]
        public Impulse Next;

        public sealed override void Run(C context)
        {
            if (!Do(context))
                context.BreakExecution();
        }

        protected abstract bool Do(C context);
    }

    public abstract class ActionBranchNode<C> : ActionNode<C>
        where C : ExecutionContext
    {
        public override void Run(C context) => context.ContinueWith(Do(context));

        protected abstract Impulse Do(C context);
    }
}
