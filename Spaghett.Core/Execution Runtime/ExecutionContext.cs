using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public class ExecutionContext
    {
        public ValueStack Values { get; private set; }
        public ObjectStack Objects { get; private set; }

        public IAction Continuation { get; internal set; }
        public int ImpulseExport { get; internal set; } = -1;

        public int CurrentFramePins => _frames[_currentFrameIndex].pinCount;

        public IExecutionRuntime CurrentRuntime
        {
            get
            {
                if (_allocatedFrames == 0)
                    return null;

                return _frames[_currentFrameIndex].runtime;
            }
        }

        Stack<ExecutionImpulseExportHandler> _impulseExportHandlers = new Stack<ExecutionImpulseExportHandler>();

        struct StackFrame
        {
            public int valueBottom;
            public int objectBottom;
            public ushort pinCount;
            public ushort sourceFrame;
            public IExecutionRuntime runtime;
        }

        StackFrame[] _frames = new StackFrame[1024];
        ushort _allocatedFrames;
        ushort _currentFrameIndex;

        int[] _stackLayout;
        int _valueSize;
        int _objectSize;

        public ExecutionContext()
        {
            Values = new ValueStack();
            Objects = new ObjectStack();
        }

        public void SetStackLayout(int[] layout, int valueSize, int objectSize)
        {
            _stackLayout = layout;
            _valueSize = valueSize;
            _objectSize = objectSize;
        }

        public void PopInputs()
        {
            if (_valueSize > 0)
                Values.Pop(_valueSize);

            if (_objectSize > 0)
                Objects.Pop(_objectSize);
        }

        public T ReadValue<T>(int index) where T : unmanaged => ReadValueDirect<T>(_stackLayout[index]);
        public T ReadObject<T>(int index) => ReadObjectDirect<T>(_stackLayout[index]);
        public T ReadValue<T>(int index, int offset) where T : unmanaged
        {
            var stackOffset = _stackLayout[index];

            if (stackOffset >= 0)
                stackOffset += offset;

            return ReadValueDirect<T>(stackOffset);
        }
        public T ReadObject<T>(int index, int offset)
        {
            var stackOffset = _stackLayout[index];

            if (stackOffset >= 0)
                stackOffset += offset;

            return ReadObjectDirect<T>(stackOffset);
        }

        public T ReadValueDirect<T>(int offset) where T : unmanaged
        {
            return Values.Read<T>(offset);
        }

        public T ReadObjectDirect<T>(int offset)
        {
            return Objects.Read<T>(offset);
        }

        public void AllocateFrame(int valueSize, int objectSize, IExecutionRuntime runtime)
        {
            if(_allocatedFrames > 0)
            {
                // ensure that values and objects are set to the proper bottom
                ref var topFrame = ref _frames[_allocatedFrames - 1];

                Values.Bottom = topFrame.valueBottom;
                Objects.Bottom = topFrame.objectBottom;
            }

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

            _currentFrameIndex = _allocatedFrames;

            _allocatedFrames++;

            Console.WriteLine($"AllocateFrame()");
        }

        public void DeallocateFrame()
        {
            if (_currentFrameIndex != _allocatedFrames - 1)
                throw new InvalidOperationException("Cannot deallocate frame that's not on the top");

            ref var frame = ref _frames[_currentFrameIndex];

            if (frame.pinCount > 0)
                throw new InvalidOperationException("Current frame is still pinned, cannot deallocated");

            // don't keep references to runtimes, so GC can do its job
            // the rest is fine to be left as is, it's just values that'll be recycled
            frame.runtime = null;

            _allocatedFrames--;

            if(_allocatedFrames > 0)
                StepIntoFrame(frame.sourceFrame);

            Console.WriteLine($"DeallocateFrame()");
        }

        public void PinFrame()
        {
            Console.WriteLine("PinFrame " + _currentFrameIndex);

            ref var frame = ref _frames[_currentFrameIndex];
            frame.pinCount++;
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

        public bool UnpinFrame()
        {
            Console.WriteLine("UnpinFrame " + _currentFrameIndex);

            ref var frame = ref _frames[_currentFrameIndex];

            frame.pinCount--;

            return frame.pinCount == 0;
        }

        public void ContinueWith(Impulse impulse)
        {
            if (Continuation != null)
                throw new InvalidOperationException("Continuation is already set!");

            Continuation = impulse.Target;
        }

        public void ContinueWith(IAction action)
        {
            if (Continuation != null)
                throw new InvalidOperationException("Continuation is already set!");

            Continuation = action;
        }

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

        internal void PopImpulseExportHandler() => _impulseExportHandlers.Pop();

        internal void InvokeImpulseExport(int index)
        {
            Console.WriteLine("Impulse export: " + index);

            if (_impulseExportHandlers.Count == 0)
                return;

            _impulseExportHandlers.Peek()(this, index);
        }
    }

    public static class ExecutionContextExtensions
    {
        public static T ReadValue<T>(this ValueInput<T> input, ExecutionContext context) where T : unmanaged => throw new NotImplementedException();
        public static T ReadObject<T>(this ObjectInput<T> input, ExecutionContext context) => throw new NotImplementedException();
        public static T ReadValue<T>(this IInputList list, int index, ExecutionContext context) where T : unmanaged => throw new NotImplementedException();
        public static T ReadObject<T>(this IInputList list, int index, ExecutionContext context) => throw new NotImplementedException();
        public static T ReadValue<T>(this ValueInputList<T> list, int index, ExecutionContext context) where T : unmanaged => throw new NotImplementedException();
        public static T ReadObject<T>(this ObjectInputList<T> list, int index, ExecutionContext context) => throw new NotImplementedException();

        // It's not recommended to actually use these directly, they're just there to make weaving easier
        public static T ReadValue<T>(this int index, ExecutionContext context) where T : unmanaged => context.ReadValue<T>(index);
        public static T ReadObject<T>(this int index, ExecutionContext context) => context.ReadObject<T>(index);
        public static T ReadValueDirect<T>(this int offset, ExecutionContext context) where T : unmanaged => context.ReadValueDirect<T>(offset);
        public static T ReadObjectDirect<T>(this int offset, ExecutionContext context) => context.ReadObjectDirect<T>(offset);

        public static T ReadValue<T>(this IInputList list, int index, ExecutionContext context, int listOffset)
            where T : unmanaged
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadValue<T>(listOffset + index);
        }

        public static T ReadObject<T>(this IInputList list, int index, ExecutionContext context, int listOffset)
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadObject<T>(listOffset + index);
        }

        public static T ReadValue<T>(this ValueInputList<T> list, int index, ExecutionContext context, int listOffset)
            where T : unmanaged
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadValue<T>(listOffset + index);
        }

        public static T ReadObject<T>(this ObjectInputList<T> list, int index, ExecutionContext context, int listOffset)
        {
            if (index < 0 || index >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return context.ReadObject<T>(listOffset + index);
        }

        // Evaluation
        public static T Evaluate<T>(this ValueInput<T> input, ExecutionContext context)
            where T : unmanaged
        {
            if (input.Source == null)
                return default;

            return context.CurrentRuntime.EvaluateValue<T>(input.Source, context);
        }

        public static T Evaluate<T>(this ObjectInput<T> input, ExecutionContext context)
        {
            if (input.Source == null)
                return default;

            return context.CurrentRuntime.EvaluateObject<T>(input.Source, context);
        }

        // Writing values
        public static void Write<T>(this ValueOutput<T> output, T value, ExecutionContext context)
            where T : unmanaged
        {
            context.CurrentRuntime.SetValue(output, value, context);
        }

        public static void Write<T>(this ObjectOutput<T> output, T value, ExecutionContext context)
        {
            context.CurrentRuntime.SetObject(output, value, context);
        }

        public static void Execute(this IImpulse impulse, ExecutionContext context)
        {
            if(impulse.Target != null)
                context.CurrentRuntime.Execute(impulse.Target, context);
        }
    }
}
