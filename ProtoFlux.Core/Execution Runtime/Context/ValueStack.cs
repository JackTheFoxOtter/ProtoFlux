using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace ProtoFlux.Runtimes.Execution
{
    public class ValueStack
    {
        public int Top { get; private set; }
        public int Bottom { get; internal set; }
        public int Size => stack.Length;

        byte[] stack = new byte[10 * 1024];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int GetBottomPosition(int bottom, int offset) => Size - bottom + offset;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void Push<T>(T value)
            where T : unmanaged
        {
            var newTop = Top + sizeof(T);
            
            if (newTop > Size - Bottom)
                throw new Exception($"Stack doesn't have enough capacity to hold value of type {typeof(T)}. Bottom: {Bottom}, Top: {Top}, Size: {Size}");

            ref var data = ref stack[Top];

            Unsafe.WriteUnaligned(ref data, value);

            Top = newTop;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        unsafe int GetPosition<T>(int offset)
            where T : unmanaged
        {
            if (offset < 0)
            {
                // read from the top
                var pos = Top + offset;

#if DEBUG
                if (pos < 0 || pos + sizeof(T) > Top)
                    throw new ArgumentOutOfRangeException("Read location is out of range");
#endif

                return pos;
            }
            else
            {
                // read from the bottom
                var pos = GetBottomPosition(Bottom, offset);

#if DEBUG
                if (pos < Top || pos + sizeof(T) > Size)
                    throw new ArgumentOutOfRangeException("Read location is out of range");
#endif

                return pos;
            }
        }

        public unsafe T Pop<T>()
            where T : unmanaged
        {
            Pop(sizeof(T));

            ref var data = ref stack[Top];

            return Unsafe.ReadUnaligned<T>(ref data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe T Read<T>(int offset)
            where T : unmanaged
        {
            ref var data = ref stack[GetPosition<T>(offset)];

            return Unsafe.ReadUnaligned<T>(ref data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void Write<T>(int offset, T value)
            where T : unmanaged
        {
            ref var data = ref stack[GetPosition<T>(offset)];

            Unsafe.WriteUnaligned<T>(ref data, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe ref T Access<T>(int offset)
            where T : unmanaged
        {
            ref var data = ref stack[GetPosition<T>(offset)];

            return ref Unsafe.As<byte, T>(ref data);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Pop(int size)
        {
            Top -= size;

            if (Top < 0)
            {
                Top += size;
                throw new InvalidOperationException($"Stack underflow");
            }
        }

        public void Store(int size, int offset)
        {
            if (offset < 0)
                throw new ArgumentOutOfRangeException(nameof(offset));

            // we can pop here, because pop doesn't clear the previous data
            // The Top after this is already adjusted
            Pop(size);

            var pos = Size - Bottom + offset;

            if (pos < Top)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Array.Copy(stack, Top, stack, pos, size);
        }

        public void Load(int size, int offset)
        {
            if (offset < 0)
                throw new ArgumentOutOfRangeException(nameof(offset));

            var newTop = Top + size;
            var pos = Size - Bottom + offset;

            if (newTop > Size - Bottom)
                throw new Exception("Stack overflow");

            if (pos < newTop)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Array.Copy(stack, pos, stack, Top, size);

            Top = newTop;
        }

        public void Allocate(int size)
        {
            Bottom += size;

            if (Bottom > (Size - Top))
            {
                Bottom -= size;
                throw new InvalidOperationException("Stack overflow");
            }
        }

        public void Clear(int position, int size)
        {
            Array.Clear(stack, Size - Bottom + position, size);
        }

        public void DeAllocate(int size)
        {
            Bottom -= size;

            if(Bottom < 0)
            {
                Bottom += size;
                throw new InvalidOperationException("Stack underflow");
            }
        }

        public void CopyBottomTo(int sourceBottom, int targetBottom, int size, ValueStack target)
        {
            var sourcePos = GetBottomPosition(sourceBottom, 0);
            var targetPos = target.GetBottomPosition(targetBottom, 0);

            Buffer.BlockCopy(stack, sourcePos, target.stack, targetPos, size);
        }

        public Span<byte> GetRawStack() => stack;
    }
}
