using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public class ExecutionContext
    {
        public ValueStack Values { get; private set; }
        public ObjectStack Objects { get; private set; }

        public int ImpulseExport { get; internal set; } = -1;

        public int CurrentFramePins => _frames[_currentFrameIndex].pinCount;

        public int CurrentValueStoreOffset => _frames[_currentFrameIndex].valueStoreOffset;
        public int CurrentObjectStoreOffset => _frames[_currentFrameIndex].objectStoreOffset;

        public SharedExecutionScope SharedScope { get; set; }

        public bool IsEmpty => _allocatedFrames == 0;
        public ushort CurrentFrameIndex => _currentFrameIndex;
        public bool CurrentFrameIsTop => _currentFrameIndex == (_allocatedFrames - 1);

        public int MaxDepth { get; set; } = 256;
        public int AutoYieldSafetyDepth { get; set; } = 128;
        public int CurrentDepth { get; private set; }
        public int InheritedDepth { get; private set; }
        public bool AbortExecution { get; set; }

        public IExecutionRuntime CurrentRuntime
        {
            get
            {
                if (IsEmpty)
                    return null;

                return _frames[_currentFrameIndex].runtime;
            }
        }

        public IExecutionNestedNode CurrentNestedNode
        {
            get
            {
                if (IsEmpty)
                    return null;

                return _frames[_currentFrameIndex].nestedNode;
            }
        }

        public ScopePoint CurrentScope
        {
            get
            {
                if (IsEmpty)
                    return SharedScope.RootScope;

                return _frames[_currentFrameIndex].sharedScope;
            }
        }

        public IExecutionRuntime GetFrameRuntime(int frameIndex)
        {
            if (frameIndex > _allocatedFrames)
                throw new ArgumentOutOfRangeException(nameof(frameIndex));

            return _frames[frameIndex].runtime;
        }

        public IExecutionNestedNode GetFrameNestedNode(int frameIndex)
        {
            if (frameIndex > _allocatedFrames)
                throw new ArgumentOutOfRangeException(nameof(frameIndex));

            return _frames[frameIndex].nestedNode;
        }

        public int GetFrameSource(int frameIndex)
        {
            if (frameIndex > _allocatedFrames)
                throw new ArgumentOutOfRangeException(nameof(frameIndex));

            return _frames[frameIndex].sourceFrame;
        }

        Stack<ExecutionImpulseExportHandler> _impulseExportHandlers = new Stack<ExecutionImpulseExportHandler>();
        Stack<ExecutionAsyncImpulseExportHandler> _asyncImpulseExportHandlers = new Stack<ExecutionAsyncImpulseExportHandler>();

        public struct StackFrame
        {
            public int valueBottom;
            public int objectBottom;

            public ushort pinCount;
            public ushort sourceFrame;

            public int valueStoreOffset;
            public int objectStoreOffset;

            public IExecutionRuntime runtime;
            public IExecutionNestedNode nestedNode;
            public ScopePoint sharedScope;

            public override string ToString() => $"Value: {valueBottom}; Object: {objectBottom}; Pins: {pinCount}; Source: {sourceFrame}; ValueStore: {valueStoreOffset}; ObjectStore: {objectStoreOffset}; Runtime: {runtime}";
        }

        struct StackLayout
        {
            public short valueSize;
            public short objectSize;

            public short[] layout;
        }

        StackFrame[] _frames = new StackFrame[1024];
        ushort _allocatedFrames;
        ushort _currentFrameIndex;

        StackLayout stackLayout;

        Stack<StackLayout> stackLayouts = new Stack<StackLayout>();

        HashSet<IExecutionRuntime> onceEnteredRuntimes = new HashSet<IExecutionRuntime>();

        public ExecutionContext() : this(new SharedExecutionScope())
        {

        }

        public ExecutionContext(SharedExecutionScope scope)
        {
            Values = new ValueStack();
            Objects = new ObjectStack();

            SharedScope = scope;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetStackLayout(short[] layout, short valueSize, short objectSize)
        {
            stackLayout.valueSize = valueSize;
            stackLayout.objectSize = objectSize;
            stackLayout.layout = layout;
        }

        public string StackLayoutDebug() => $"ValueSize: {stackLayout.valueSize}, ObjectSize: {stackLayout.objectSize}, Layout: [{string.Join("; ", stackLayout.layout ?? new short[0])}]";

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PushStackLayout() => stackLayouts.Push(stackLayout);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PopStackLayout() => stackLayout = stackLayouts.Pop();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PopInputs()
        {
            if (stackLayout.valueSize > 0)
                Values.Pop(stackLayout.valueSize);

            if (stackLayout.objectSize > 0)
                Objects.Pop(stackLayout.objectSize);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadValue<T>(int index) where T : unmanaged => ReadValueDirect<T>(stackLayout.layout[index]);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadObject<T>(int index) => ReadObjectDirect<T>(stackLayout.layout[index]);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadValue<T>(int index, int offset) where T : unmanaged
        {
            var stackOffset = (int)stackLayout.layout[index];

            if (stackOffset >= 0)
                stackOffset += offset;

            return ReadValueDirect<T>(stackOffset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadObject<T>(int index, int offset)
        {
            var stackOffset = (int)stackLayout.layout[index];

            if (stackOffset >= 0)
                stackOffset += offset;

            return ReadObjectDirect<T>(stackOffset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadValueDirect<T>(int offset) where T : unmanaged
        {
            return Values.Read<T>(offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadObjectDirect<T>(int offset)
        {
            return Objects.Read<T>(offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadStoredValue<T>(int offset)
            where T : unmanaged
        {
            ref var data = ref SharedScope.ValuesStore[CurrentValueStoreOffset + offset];

            return Unsafe.ReadUnaligned<T>(ref data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteStoredValue<T>(int offset, T value)
        {
            ref var data = ref SharedScope.ValuesStore[CurrentValueStoreOffset + offset];

            Unsafe.WriteUnaligned<T>(ref data, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref T AccessStoredValue<T>(int offset)
        {
            ref var data = ref SharedScope.ValuesStore[CurrentValueStoreOffset + offset];

            return ref Unsafe.As<byte, T>(ref data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T ReadStoredObject<T>(int offset)
        {
            if (SharedScope.ObjectsStore[CurrentObjectStoreOffset + offset] is T obj)
                return obj;

            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteStoredObject<T>(int offset, T value) => SharedScope.ObjectsStore[CurrentObjectStoreOffset + offset] = value;

        public void AllocateFrame(IExecutionRuntime runtime, IExecutionNestedNode nestedNode)
        {
            var newFrameIndex = _allocatedFrames;
            var currentScope = CurrentScope;

            ref var newFrame = ref CreateStackFrame(runtime, nestedNode);

            if (runtime.RequiresScopeData)
            {
                // must nest into the scope
                var scope = SharedScope.GetNestedScopeOrAllocate(currentScope, runtime, nestedNode);

                newFrame.sharedScope = scope;
                newFrame.valueStoreOffset = scope.ValuesStoreOffset;
                newFrame.objectStoreOffset = scope.ObjectsStoreOffset;
            }
            else
            {
                newFrame.sharedScope = currentScope; // just keep the current scope, it won't be accessed

                // Since this frame will not access the stores, use the minimum value halved
                // in case there's a bug, this will help catch invalid accessed, since a negative offset would be computed
                // Halving the value also makes sure this isn't just a incorrectly calculated offset
                newFrame.valueStoreOffset = int.MinValue >> 1;
                newFrame.objectStoreOffset = int.MinValue >> 1;
            }

            _currentFrameIndex = newFrameIndex;
        }

        ref StackFrame CreateStackFrame(IExecutionRuntime runtime, IExecutionNestedNode nestedNode)
        {
            if (_allocatedFrames > 0)
            {
                // ensure that values and objects are set to the proper bottom
                ref var topFrame = ref _frames[_allocatedFrames - 1];

                Values.Bottom = topFrame.valueBottom;
                Objects.Bottom = topFrame.objectBottom;
            }

            var valueSize = runtime.TotalValueStackSize;
            var objectSize = runtime.TotalObjectStackSize;

            if (valueSize > 0)
                Values.Allocate(valueSize);

            if (objectSize > 0)
                Objects.Allocate(objectSize);

            ref var newFrame = ref _frames[_allocatedFrames];

            newFrame.valueBottom = Values.Bottom;
            newFrame.objectBottom = Objects.Bottom;
            newFrame.pinCount = 0;
            newFrame.sourceFrame = _currentFrameIndex;
            newFrame.runtime = runtime;
            newFrame.nestedNode = nestedNode;

            _allocatedFrames++;

            return ref newFrame;
        }

        public void DeallocateFrame()
        {
            if (_currentFrameIndex != _allocatedFrames - 1)
                throw new InvalidOperationException("Cannot deallocate frame that's not on the top");

            if (_allocatedFrames == 0)
                throw new InvalidOperationException("There are currently no allocated frames");

            ref var frame = ref _frames[_currentFrameIndex];

            if (frame.pinCount > 0)
                throw new InvalidOperationException("Current frame is still pinned, cannot deallocated");

            // don't keep references to runtimes and nodes, so GC can do its job
            // the rest is fine to be left as is, it's just values that'll be recycled
            frame.runtime = null;
            frame.nestedNode = null;

            _allocatedFrames--;

            if(_allocatedFrames > 0)
                StepIntoFrame(frame.sourceFrame);
            else
            {
                // We're back at the root, must reset
                Values.Bottom = 0;
                Objects.Bottom = 0;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PinFrame()
        {
            ref var frame = ref _frames[_currentFrameIndex];

            // We check increment here to make sure it doesn't overflow, which would cause issues
            // This could happen if for some reason there's a huge amount of pins on the given frame
            // but this should pretty much never happen (maybe for some insane setups)
            checked
            {
                frame.pinCount++;
            }
        }

        public ushort ReturnToPreviousFrame()
        {
            ref var frame = ref _frames[_currentFrameIndex];

            var current = _currentFrameIndex;

            StepIntoFrame(frame.sourceFrame);

            return current;
        }

        public void StepIntoFrame(ushort index)
        {
            _currentFrameIndex = index;

            ref var frame = ref _frames[index];

            Values.Bottom = frame.valueBottom;
            Objects.Bottom = frame.objectBottom;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool UnpinFrame()
        {
            ref var frame = ref _frames[_currentFrameIndex];

            // We check the decrement to make sure this doesn't overflow, which would be a bug
            // meaning that there's mismatch in number of pins and unpins
            checked
            {
                frame.pinCount--;
            }

            return frame.pinCount == 0;
        }

        public Span<StackFrame> GetRawStackFrame() => _frames;

        internal void PopToLocal(in LocalNodeData mapping)
        {
            // store the result in static location
            if (mapping.valueSize > 0)
                Values.Store(mapping.valueSize, mapping.valueStart);

            if (mapping.objectSize > 0)
                Objects.Store(mapping.objectSize, mapping.objectStart);
        }

        internal void PushFromLocal(in LocalNodeData mapping)
        {
            // store the result in static location
            if (mapping.valueSize > 0)
                Values.Load(mapping.valueSize, mapping.valueStart);

            if (mapping.objectSize > 0)
                Objects.Load(mapping.objectSize, mapping.objectStart);
        }

        internal void PushImpulseExportHandler(ExecutionImpulseExportHandler handler)
        {
            _impulseExportHandlers.Push(handler);
        }

        internal void PushAsyncImpulseExportHandler(ExecutionAsyncImpulseExportHandler handler)
        {
            _asyncImpulseExportHandlers.Push(handler);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PopImpulseExportHandler() => _impulseExportHandlers.Pop();
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PopAsyncImpulseExportHandler() => _asyncImpulseExportHandlers.Pop();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InvokeImpulseExport(int index)
        {
            // TODO!!! Should this throw exception?
            if (_impulseExportHandlers.Count == 0)
                return;

            _impulseExportHandlers.Peek()(this, index);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task InvokeAsyncImpulseExport(int index)
        {
            if (_asyncImpulseExportHandlers.Count == 0)
                return Task.CompletedTask;

            return _asyncImpulseExportHandlers.Peek()(this, index);
        }

        public void CaptureContextFrom(ExecutionContext source)
        {
            if (_allocatedFrames > 0)
                throw new InvalidOperationException("Cannot capture context when there are already allocated frames.");

            // Copy the shared scope reference (it's shared after all!)
            SharedScope = source.SharedScope;

            source.WalkStackAndCopyTo(source._currentFrameIndex, this);

            _currentFrameIndex = (ushort)(_allocatedFrames - 1);
        }

        public NodeContextPath CaptureContextPath() => CaptureContextPath(out _);

        public NodeContextPath CaptureContextPath(out IExecutionRuntime rootRuntime)
        {
            var stackDepth = ComputeStackDepth();

            // we are in the root stack frame, there is no path
            if (stackDepth == 1)
            {
                rootRuntime = _frames[CurrentFrameIndex].runtime;
                return new NodeContextPath();
            }

            var path = new INode[stackDepth - 1];

            int index = path.Length - 1;

            ushort frameIndex = CurrentFrameIndex;

            while (_frames[frameIndex].sourceFrame != frameIndex)
            {
                ref var frame = ref _frames[frameIndex];

                path[index--] = frame.nestedNode;

                frameIndex = frame.sourceFrame;
            }

            rootRuntime = _frames[frameIndex].runtime;

            return new NodeContextPath(path);
        }

        public bool IsCurrentPath(IExecutionRuntime rootRuntime, NodeContextPath path)
        {
            int index = path.PathLength - 1;
            ushort frameIndex = CurrentFrameIndex;

            while (_frames[frameIndex].sourceFrame != frameIndex)
            {
                if (index < 0)
                    return false;

                ref var frame = ref _frames[frameIndex];

                if (frame.nestedNode != path[index--])
                    return false;

                frameIndex = frame.sourceFrame;
            }

            // the path doesn't match
            if (index >= 0)
                return false;

            return _frames[frameIndex].runtime == rootRuntime;
        }

        public int ComputeStackDepth()
        {
            int depth = 0;

            ushort frameIndex;
            var sourceFrame = CurrentFrameIndex;

            do
            {
                frameIndex = sourceFrame;

                ref var frame = ref _frames[frameIndex];

                sourceFrame = frame.sourceFrame;

                depth++;

            } while (frameIndex != sourceFrame);

            return depth;
        }

        internal void EnterExecution()
        {
            if (++CurrentDepth == MaxDepth)
                throw new StackOverflowException($"ProtoFlux execution flow reached maximum depth of {CurrentDepth}");
        }

        internal async Task TryEnterAsyncExecution()
        {
            ++CurrentDepth;

            if(InheritedDepth > 0 && (CurrentDepth >= (MaxDepth - AutoYieldSafetyDepth)))
            {
                SubtractInheritedDepth();
                await Task.Yield();
            }

            if(CurrentDepth == MaxDepth)
                throw new StackOverflowException($"ProtoFlux execution flow reached maximum depth of {CurrentDepth}");
        }

        internal void ExitExecution() => CurrentDepth--;

        public void InheritExecutionDepthFrom(ExecutionContext context)
        {
            InheritedDepth = context.CurrentDepth;
            CurrentDepth = InheritedDepth;
        }

        public void SubtractInheritedDepth()
        {
            if(InheritedDepth > 0)
            {
                CurrentDepth -= InheritedDepth;
                InheritedDepth = 0;
            }
        }

        public void ClearExecutionDepth()
        {
            CurrentDepth = 0;
            InheritedDepth = 0;
        }

        void WalkStackAndCopyTo(ushort frameIndex, ExecutionContext target)
        {
            ref var frame = ref _frames[frameIndex];

            // Walk all the way to the top of the frames first
            if (frame.sourceFrame != frameIndex)
                WalkStackAndCopyTo(frame.sourceFrame, target);

            ref var targetFrame = ref target.CreateStackFrame(frame.runtime, frame.nestedNode);

            // The shared scope is shared, so we can just assign it directly, no copy needed
            targetFrame.sharedScope = frame.sharedScope;

            targetFrame.valueStoreOffset = frame.valueStoreOffset;
            targetFrame.objectStoreOffset = frame.objectStoreOffset;

            // Copy the value and object bottoms
            Values.CopyBottomTo(frame.valueBottom, targetFrame.valueBottom, frame.runtime.TotalValueStackSize, target.Values);
            Objects.CopyBottomTo(frame.objectBottom, targetFrame.objectBottom, frame.runtime.TotalObjectStackSize, target.Objects);
        }

        public bool TryEnterRuntimeOnce(IExecutionRuntime runtime) => onceEnteredRuntimes.Add(runtime);
        public void ExitRuntimeOnce(IExecutionRuntime runtime)
        {
            if (!onceEnteredRuntimes.Remove(runtime))
                throw new InvalidOperationException("Runtime wasn't currently entered: " + runtime);
        }
    }

    public static class ExecutionContextExtensions
    {
        static NotImplementedException Exception() => new NotImplementedException("This method must be replaced by NodeWeaver");

        public static T ReadValue<T>(this ValueArgument<T> input, ExecutionContext context) where T : unmanaged => throw Exception();
        public static T ReadObject<T>(this ObjectArgument<T> input, ExecutionContext context) => throw Exception();
        public static T ReadValue<T>(this IInputList list, int index, ExecutionContext context) where T : unmanaged => throw Exception();
        public static T ReadObject<T>(this IInputList list, int index, ExecutionContext context) => throw Exception();
        public static T ReadValue<T>(this ValueArgumentList<T> list, int index, ExecutionContext context) where T : unmanaged => throw Exception();
        public static T ReadObject<T>(this ObjectArgumentList<T> list, int index, ExecutionContext context) => throw Exception();

        // It's not recommended to actually use these directly, they're just there to make weaving easier
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadValue<T>(this int index, ExecutionContext context) where T : unmanaged => context.ReadValue<T>(index);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadObject<T>(this int index, ExecutionContext context) => context.ReadObject<T>(index);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadValueDirect<T>(this int offset, ExecutionContext context) where T : unmanaged => context.ReadValueDirect<T>(offset);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadObjectDirect<T>(this int offset, ExecutionContext context) => context.ReadObjectDirect<T>(offset);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadValue<T>(this IInputList list, int index, ExecutionContext context, int listOffset)
            where T : unmanaged
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadValue<T>(listOffset + index);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadObject<T>(this IInputList list, int index, ExecutionContext context, int listOffset)
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadObject<T>(listOffset + index);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadValue<T>(this ValueArgumentList<T> list, int index, ExecutionContext context, int listOffset)
            where T : unmanaged
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadValue<T>(listOffset + index);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadObject<T>(this ObjectArgumentList<T> list, int index, ExecutionContext context, int listOffset)
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadObject<T>(listOffset + index);
        }

        // Evaluation
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Evaluate<T>(this ValueInput<T> input, ExecutionContext context, T defaultValue = default)
            where T : unmanaged
        {
            if (input.Source == null)
                return defaultValue;

            return context.CurrentRuntime.EvaluateValue<T>(input.Source, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Evaluate<T>(this ObjectInput<T> input, ExecutionContext context, T defaultValue = default)
        {
            if (input.Source == null)
                return defaultValue;

            return context.CurrentRuntime.EvaluateObject<T>(input.Source, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Evaluate<T>(this ValueInputList<T> input, int index, ExecutionContext context, T defaultValue = default)
            where T : unmanaged
        {
            var source = input.GetInputSource(index);

            if (source == null)
                return defaultValue;

            return context.CurrentRuntime.EvaluateValue<T>(source, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Evaluate<T>(this ObjectInputList<T> input, int index, ExecutionContext context, T defaultValue = default)
        {
            var source = input.GetInputSource(index);

            if (source == null)
                return defaultValue;

            return context.CurrentRuntime.EvaluateObject<T>(source, context);
        }

        // Writing values
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write<T>(this ValueOutput<T> output, T value, ExecutionContext context)
            where T : unmanaged
        {
            context.CurrentRuntime.SetValue(output, value, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write<T>(this ObjectOutput<T> output, T value, ExecutionContext context)
        {
            context.CurrentRuntime.SetObject(output, value, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Execute(this IImpulse impulse, ExecutionContext context)
        {
            if(impulse is ICall call)
            {
                if (call.Target == null)
                    return;

                context.CurrentRuntime.Execute(call.Target, context);
            }
            else
                throw new InvalidOperationException("Dynamic execution can only be invoked on Calls");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task ExecuteAsync(this IImpulse impulse, ExecutionContext context)
        {
            if (impulse is ICall call)
            {
                if (call.Target == null)
                    return Task.CompletedTask;

                context.CurrentRuntime.Execute(call.Target, context);

                return Task.CompletedTask;
            }
            else if(impulse is IAsyncCall asyncCall)
            {
                if (asyncCall.Target == null)
                    return Task.CompletedTask;

                return context.CurrentRuntime.ExecuteAsync(asyncCall.Target, context);
            }
            else
                throw new InvalidOperationException("Dynamic execution can only be invoked on Calls");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Execute(this ICall call, ExecutionContext context)
        {
            if (call.Target == null)
                return;

            context.CurrentRuntime.Execute(call.Target, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Execute(this Call call, ExecutionContext context)
        {
            if (call.Target == null)
                return;

            context.CurrentRuntime.Execute(call.Target, context);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Task ExecuteAsync(this AsyncCall call, ExecutionContext context)
        {
            if (call.Target == null)
                return Task.CompletedTask;

            return context.CurrentRuntime.ExecuteAsync(call.Target, context);
        }

        // Helpers

        public static void MoveToContext<C>(this C context, NodeContextPath previousPath, NodeContextPath nextPath)
            where C : ExecutionContext
        {
            var sharedRootLength = previousPath.FindSharedRootLength(nextPath);

            int position = previousPath.PathLength;

            // Exit the contexts, all the way to the shared root
            while (position > sharedRootLength)
            {
                context.UnpinFrame();
                ((NestedNode<C>)previousPath[--position]).ExitTargetFrame(context);
            }

            // Nest into the target path
            while (position < nextPath.PathLength)
            {
                ((NestedNode<C>)nextPath[position++]).EnterTargetFrame(context);
                context.PinFrame();
            }
        }
    }
}
